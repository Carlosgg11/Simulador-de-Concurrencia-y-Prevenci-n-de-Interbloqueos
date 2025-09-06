using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using static SimuladorConcurrencia_Interbloqueos.Form1.Filosofo;

namespace SimuladorConcurrencia_Interbloqueos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboModoSimulacion.SelectedIndexChanged += comboModoSimulacion_SelectedIndexChanged;
        }

        private Filosofo[] filosofos;
        private object[] tenedores;
        private string[] estados;
        private bool modoSemaforo = false;
        private bool modoOrdenRecursos = false;
        private int ciclosEjecutados = 0;
        private DateTime inicioSimulacion;
        private ModoSimulacion modoSimulacionActual = ModoSimulacion.Normal;
        private bool simulacionActiva = false;
        private bool simulacionPausada = false;
        public ManualResetEvent pausaSimulacion = new ManualResetEvent(true);
        private bool modoConcurrenciaSeleccionado = false;
        private bool modoSimulacionSeleccionado = false;
        public static Semaphore semaforoGlobal = new Semaphore(2, 2);
        public bool[] tenedoresOcupados = new bool[5]; // uno entre cada filósofo
        public int[,] asignaciones = new int[5, 2]; // [filósofo, recurso] → 0: R1 (izq), 1: R2 (der)

        public class Filosofo
        {
            public int Id { get; }
            private object tenedorIzquierdo;
            private object tenedorDerecho;
            private Form1 form;
            private Thread hilo;
            public int intentosFallidos = 0;
            public bool estaBloqueado => intentosFallidos >= 10;

            public Filosofo(int id, object izq, object der, Form1 formRef)
            {
                Id = id;
                tenedorIzquierdo = izq;
                tenedorDerecho = der;
                form = formRef;
                hilo = new Thread(new ThreadStart(CicloVida));
            }

            // Enum para los modos de simulación
            public enum ModoSimulacion
            {
                Normal,
                Agresivo,
                Seguro,
                SinPrevencion
            }

            public void Iniciar() => hilo.Start();

            private void CicloVida()
            {
                while (form.simulacionActiva)
                {
                    form.pausaSimulacion.WaitOne(); // Se bloquea aquí si está en pausa

                    Pensar();
                    Comer();
                }
            }

            private void Pensar()
            {
                form.ActualizarEstado(Id, "Pensando");

                for (int i = 0; i < 10; i++)
                {
                    while (!form.simulacionActiva || form.simulacionPausada)
                    {
                        Thread.Sleep(100); // Espera activa hasta que se reanude
                    }

                    Thread.Sleep(100);
                }
            }

            private void Comer()
            {
                Console.WriteLine("Modo actual: " + form.modoSimulacionActual);
                if (!form.simulacionActiva) return;

                Random rnd = new Random();

                while (form.simulacionPausada)
                    Thread.Sleep(100);

                bool comio = false;

                while (!comio && form.simulacionActiva)
                {
                    if (form.simulacionPausada)
                    {
                        Thread.Sleep(100);
                        continue;
                    }

                    if (form.modoSemaforo)
                    {
                        Form1.semaforoGlobal.WaitOne();

                        try
                        {
                            lock (tenedorIzquierdo)
                            {
                                form.ActualizarAsignacion(Id, 1, 0);

                                lock (tenedorDerecho)
                                {
                                    form.ActualizarAsignacion(Id, 1, 1);
                                    form.ActualizarEstado(Id, "Comiendo");

                                    for (int i = 0; i < 10; i++)
                                    {
                                        while (form.simulacionPausada)
                                            Thread.Sleep(100);

                                        if (!form.simulacionActiva) return;
                                        Thread.Sleep(50 + rnd.Next(0, 50));
                                    }

                                    form.ActualizarAsignacion(Id, 1, 0);
                                }

                                form.ActualizarAsignacion(Id, 0, 0);
                            }
                        }
                        finally
                        {
                            Form1.semaforoGlobal.Release();
                        }

                        comio = true;
                    }
                    else if (form.modoOrdenRecursos)
                    {
                        object primero = Id % 2 == 0 ? tenedorIzquierdo : tenedorDerecho;
                        object segundo = Id % 2 == 0 ? tenedorDerecho : tenedorIzquierdo;

                        lock (primero)
                        {
                            form.ActualizarAsignacion(Id,
                                primero == tenedorIzquierdo ? 1 : 0,
                                primero == tenedorDerecho ? 1 : 0);

                            lock (segundo)
                            {
                                form.ActualizarAsignacion(Id, 1, 1);
                                form.ActualizarEstado(Id, "Comiendo");

                                for (int i = 0; i < 10; i++)
                                {
                                    while (form.simulacionPausada)
                                        Thread.Sleep(100);

                                    if (!form.simulacionActiva) return;
                                    Thread.Sleep(50 + rnd.Next(0, 50));
                                }

                                form.ActualizarAsignacion(Id, 0, 0);
                                comio = true;
                            }

                            form.ActualizarAsignacion(Id, 0, 0);
                        }
                    }
                    else
                    {
                        switch (form.modoSimulacionActual)
                        {
                            case ModoSimulacion.Normal:
                                lock (tenedorIzquierdo)
                                {
                                    form.ActualizarAsignacion(Id, 1, 0);
                                    Thread.Sleep(50 + rnd.Next(0, 50));

                                    lock (tenedorDerecho)
                                    {
                                        form.ActualizarAsignacion(Id, 1, 1);
                                        form.ActualizarEstado(Id, "Comiendo");

                                        for (int i = 0; i < 10; i++)
                                        {
                                            while (form.simulacionPausada)
                                                Thread.Sleep(100);

                                            if (!form.simulacionActiva) return;
                                            Thread.Sleep(50 + rnd.Next(0, 50));
                                        }

                                        form.ActualizarAsignacion(Id, 1, 0);
                                        comio = true;
                                    }

                                    form.ActualizarAsignacion(Id, 0, 0);
                                }
                                break;

                            case ModoSimulacion.Agresivo:
                                bool tomadoIzq = Monitor.TryEnter(tenedorIzquierdo);
                                bool tomadoDer = Monitor.TryEnter(tenedorDerecho);

                                if (tomadoIzq && tomadoDer)
                                {
                                    try
                                    {
                                        form.ActualizarAsignacion(Id, 1, 1);
                                        form.ActualizarEstado(Id, "Comiendo");

                                        for (int i = 0; i < 10; i++)
                                        {
                                            while (form.simulacionPausada)
                                                Thread.Sleep(100);

                                            if (!form.simulacionActiva) return;
                                            Thread.Sleep(50 + rnd.Next(0, 50));
                                        }

                                        comio = true;
                                    }
                                    finally
                                    {
                                        Monitor.Exit(tenedorIzquierdo);
                                        Monitor.Exit(tenedorDerecho);
                                        form.ActualizarAsignacion(Id, 0, 0);
                                    }
                                }
                                else
                                {
                                    if (tomadoIzq) Monitor.Exit(tenedorIzquierdo);
                                    if (tomadoDer) Monitor.Exit(tenedorDerecho);
                                    form.ActualizarEstado(Id, "Esperando");
                                    Thread.Sleep(50 + rnd.Next(0, 50));
                                }
                                break;

                            case ModoSimulacion.Seguro:
                                object primero = tenedorIzquierdo.GetHashCode() < tenedorDerecho.GetHashCode()
                                    ? tenedorIzquierdo : tenedorDerecho;
                                object segundo = tenedorIzquierdo.GetHashCode() < tenedorDerecho.GetHashCode()
                                    ? tenedorDerecho : tenedorIzquierdo;

                                lock (primero)
                                {
                                    form.ActualizarAsignacion(Id,
                                        primero == tenedorIzquierdo ? 1 : 0,
                                        primero == tenedorDerecho ? 1 : 0);

                                    Thread.Sleep(50 + rnd.Next(0, 50));

                                    lock (segundo)
                                    {
                                        form.ActualizarAsignacion(Id, 1, 1);
                                        form.ActualizarEstado(Id, "Comiendo");

                                        for (int i = 0; i < 10; i++)
                                        {
                                            while (form.simulacionPausada)
                                                Thread.Sleep(100);

                                            if (!form.simulacionActiva) return;
                                            Thread.Sleep(50 + rnd.Next(0, 50));
                                        }

                                        form.ActualizarAsignacion(Id, 0, 0);
                                        comio = true;
                                    }

                                    form.ActualizarAsignacion(Id, 0, 0);
                                }
                                break;

                            case ModoSimulacion.SinPrevencion:
                                bool izqTomado = Monitor.TryEnter(tenedorIzquierdo);
                                bool derTomado = Monitor.TryEnter(tenedorDerecho);

                                if (izqTomado && derTomado)
                                {
                                    try
                                    {
                                        form.ActualizarAsignacion(Id, 1, 1);
                                        form.ActualizarEstado(Id, "Comiendo");

                                        for (int i = 0; i < 10; i++)
                                        {
                                            while (form.simulacionPausada)
                                                Thread.Sleep(100);

                                            if (!form.simulacionActiva) return;
                                            Thread.Sleep(50 + rnd.Next(0, 50));
                                        }

                                        comio = true;
                                    }
                                    finally
                                    {
                                        Monitor.Exit(tenedorIzquierdo);
                                        Monitor.Exit(tenedorDerecho);
                                        form.ActualizarAsignacion(Id, 0, 0);
                                    }
                                }
                                else
                                {
                                    // Liberar si solo uno fue tomado
                                    if (izqTomado) Monitor.Exit(tenedorIzquierdo);
                                    if (derTomado) Monitor.Exit(tenedorDerecho);

                                    // Mostrar qué tenedor logró tomar (si alguno)
                                    form.ActualizarAsignacion(Id,
                                        izqTomado ? 1 : 0,
                                        derTomado ? 1 : 0);

                                    form.ActualizarEstado(Id, "Esperando");

                                    // 📝 Registrar intento fallido en el log de eventos con manejo seguro
                                    if (form.listBoxEventos != null && form.listBoxEventos.IsHandleCreated)
                                    {
                                        try
                                        {
                                            Console.WriteLine($"P{Id} falló intento: izq={izqTomado}, der={derTomado}");
                                            form.listBoxEventos.Invoke(new MethodInvoker(() =>
                                            {
                                                string intento = $"P{Id} → Falló intento: ";
                                                intento += izqTomado ? "R1 " : "";
                                                intento += derTomado ? "R2 " : "";
                                                if (!izqTomado && !derTomado) intento += "ninguno";
                                                form.listBoxEventos.Items.Add(intento.Trim());
                                            }));
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error al registrar evento en ListBox: {ex.Message}");
                                        }
                                    }
                                    intentosFallidos++;
                                    if (form.modoSimulacionActual == ModoSimulacion.SinPrevencion &&
                                        form.dataGridViewEstado != null &&
                                        form.dataGridViewEstado.IsHandleCreated)
                                    {
                                        try
                                        {
                                            form.dataGridViewEstado.Invoke(new MethodInvoker(() =>
                                            {
                                                if (Id >= 0 && Id < form.dataGridViewEstado.Rows.Count)
                                                {
                                                    form.dataGridViewEstado.Rows[Id].Cells[6].Value = intentosFallidos;
                                                }
                                            }));
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error al actualizar intentos fallidos: {ex.Message}");
                                        }
                                    }
                                    Thread.Sleep(10 + rnd.Next(0, 20));
                                }
                                break;
                        }
                    }

                    if (!comio)
                    {
                        form.ActualizarEstado(Id, "Esperando");
                        Thread.Sleep(50 + rnd.Next(0, 50));
                    }
                }

                while (form.simulacionPausada)
                    Thread.Sleep(100);

                if (!form.simulacionActiva) return;

                form.ActualizarEstado(Id, "Pensando");
                form.IncrementarCiclos();
            }
        }

        public void ActualizarEstado(int id, string estado)
        {
            estados[id] = estado;

            // Actualizar DataGridView de forma segura
            if (dataGridViewEstado != null && !dataGridViewEstado.IsDisposed && dataGridViewEstado.IsHandleCreated)
            {
                try
                {
                    dataGridViewEstado.Invoke(new MethodInvoker(() =>
                    {
                        if (id >= 0 && id < dataGridViewEstado.Rows.Count)
                        {
                            dataGridViewEstado.Rows[id].Cells[5].Value = estado;
                        }
                    }));
                }
                catch (InvalidAsynchronousStateException)
                {
                    // El hilo de destino no existe, ignoramos la actualización
                }
            }

            // Agregar evento al ListBox de forma segura
            if (listBoxEventos != null && !listBoxEventos.IsDisposed)
            {
                if (listBoxEventos.InvokeRequired)
                {
                    if (listBoxEventos.IsHandleCreated)
                    {
                        try
                        {
                            listBoxEventos.Invoke(new MethodInvoker(() =>
                            {
                                listBoxEventos.Items.Add($"P{id} → {estado}");
                            }));
                        }
                        catch (InvalidAsynchronousStateException)
                        {
                            // El hilo de destino no existe, ignoramos el evento
                        }
                    }
                }
                else
                {
                    listBoxEventos.Items.Add($"P{id} → {estado}");
                }
            }

            // Forzar repintado inmediato si el estado es "Comiendo"
            if (estado == "Comiendo" && panelSimulacion != null && !panelSimulacion.IsDisposed && panelSimulacion.IsHandleCreated)
            {
                try
                {
                    panelSimulacion.Invoke(new MethodInvoker(() =>
                    {
                        panelSimulacion.Refresh(); // repinta de inmediato
                    }));
                }
                catch (InvalidAsynchronousStateException)
                {
                    // El hilo de destino no existe, ignoramos el repintado
                }
            }
            else
            {
                // Para otros estados, repintado normal
                if (panelSimulacion != null && !panelSimulacion.IsDisposed && panelSimulacion.IsHandleCreated)
                {
                    try
                    {
                        panelSimulacion.Invoke(new MethodInvoker(() =>
                        {
                            panelSimulacion.Invalidate(); // solo marca para repintar
                        }));
                    }
                    catch (InvalidAsynchronousStateException)
                    {
                        // ignorar si el hilo de destino no existe
                    }
                }
            }
        }

        public void ActualizarAsignacion(int id, int r1, int r2)
        {
            // 🧮 Actualizar matriz de asignaciones para trazabilidad visual
            if (asignaciones == null || asignaciones.GetLength(0) != 5 || asignaciones.GetLength(1) != 2)
                asignaciones = new int[5, 2]; // Inicializar si no existe

            asignaciones[id, 0] = r1; // tenedor izquierdo
            asignaciones[id, 1] = r2; // tenedor derecho

            // 📋 Actualizar DataGridView de forma segura
            if (dataGridViewEstado != null && !dataGridViewEstado.IsDisposed && dataGridViewEstado.IsHandleCreated)
            {
                try
                {
                    dataGridViewEstado.Invoke(new MethodInvoker(() =>
                    {
                        if (id >= 0 && id < dataGridViewEstado.Rows.Count)
                        {
                            dataGridViewEstado.Rows[id].Cells[1].Value = r1; // Asignación R1
                            dataGridViewEstado.Rows[id].Cells[2].Value = r2; // Asignación R2
                        }
                    }));
                }
                catch (InvalidAsynchronousStateException)
                {
                    // Ignorar si el hilo de destino no existe
                }
            }

            // 🍴 Actualizar estado de tenedores visuales
            if (tenedoresOcupados != null && tenedoresOcupados.Length == 5)
            {
                tenedoresOcupados[id] = r1 == 1;               // tenedor izquierdo
                tenedoresOcupados[(id + 1) % 5] = r2 == 1;     // tenedor derecho
            }

            // 🎨 Forzar repintado del panel para reflejar cambios
            if (panelSimulacion != null && !panelSimulacion.IsDisposed && panelSimulacion.IsHandleCreated)
            {
                try
                {
                    panelSimulacion.Invoke(new MethodInvoker(() =>
                    {
                        panelSimulacion.Invalidate(); // repintado visual
                    }));
                }
                catch (InvalidAsynchronousStateException)
                {
                    // Ignorar si el hilo de destino no existe
                }
            }
        }

        public void IncrementarCiclos()
        {
            ciclosEjecutados++;

            if (lblCotadorCiclos.IsHandleCreated && !lblCotadorCiclos.IsDisposed)
            {
                lblCotadorCiclos.Invoke(new MethodInvoker(() =>
                {
                    lblCotadorCiclos.Text = ciclosEjecutados.ToString();
                }));
            }

            TimeSpan tiempo = DateTime.Now - inicioSimulacion;

            if (lblTiempoEjecucion.IsHandleCreated && !lblTiempoEjecucion.IsDisposed)
            {
                lblTiempoEjecucion.Invoke(new MethodInvoker(() =>
                {
                    lblTiempoEjecucion.Text = $"{tiempo.TotalSeconds:F2} segundos";
                }));
            }
        }

        // Método para inicializar el ComboBox
        private void InicializarComboBoxModo()
        {
            comboModoSimulacion.Items.Add("Normal");
            comboModoSimulacion.Items.Add("Agresivo");
            comboModoSimulacion.Items.Add("Seguro");
            comboModoSimulacion.SelectedIndex = 0;
            comboModoSimulacion.SelectedIndexChanged += comboModoSimulacion_SelectedIndexChanged;
        }

        // Evento de cambio de modo
        private void comboModoSimulacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            string modoTexto = comboModoSimulacion.SelectedItem.ToString().ToLower().Trim();

            switch (modoTexto)
            {
                case "Normal":
                    modoSimulacionActual = ModoSimulacion.Normal;
                    break;
                case "Agresivo":
                    modoSimulacionActual = ModoSimulacion.Agresivo;
                    break;
                case "Seguro":
                    modoSimulacionActual = ModoSimulacion.Seguro;
                    break;
                case "Sin prevención":
                    modoSimulacionActual = ModoSimulacion.SinPrevencion;
                    break;
            }

            ActualizarModoSimulacion(modoSimulacionActual.ToString());
            modoSimulacionSeleccionado = true;

            ValidarBotonesSimulacion();
        }

        private void panelSimulacion_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int cx = panelSimulacion.Width / 2;
            int cy = panelSimulacion.Height / 2;
            int r = 100;

            if (estados == null || estados.Length < 5 || tenedoresOcupados == null)
                return;

            Point[] posicionesFilosofos = new Point[5];
            Point[] posicionesTenedores = new Point[5];

            // 🎨 Dibujar filósofos
            for (int i = 0; i < 5; i++)
            {
                double ang = i * 2 * Math.PI / 5;
                int x = cx + (int)(Math.Cos(ang) * r);
                int y = cy + (int)(Math.Sin(ang) * r);
                posicionesFilosofos[i] = new Point(x, y);

                Brush b = Brushes.Gray;

                if (estados[i] != null)
                {
                    switch (estados[i])
                    {
                        case "Comiendo": b = Brushes.Green; break;
                        case "Pensando": b = Brushes.LightBlue; break;
                        case "Esperando": b = Brushes.Gold; break;
                        case "Bloqueado": b = Brushes.Red; break;
                        default: b = Brushes.Gray; break;
                    }
                }
                
                // Si está en modo SinPrevención y el filósofo está bloqueado
                if (modoSimulacionActual == ModoSimulacion.SinPrevencion && filosofos[i].estaBloqueado)
                {
                    b = Brushes.Red;
                    estados[i] = "Bloqueado";
                }


                g.FillEllipse(b, x - 20, y - 20, 40, 40);
                g.DrawEllipse(Pens.Black, x - 20, y - 20, 40, 40);
                g.DrawString($"P{i}", new Font("Segoe UI", 9), Brushes.Black, x - 10, y - 10);
            }

            // 🍴 Dibujar tenedores y líneas de asignación
            for (int i = 0; i < 5; i++)
            {
                Point p1 = posicionesFilosofos[i];
                Point p2 = posicionesFilosofos[(i + 1) % 5];

                int tx = (p1.X + p2.X) / 2;
                int ty = (p1.Y + p2.Y) / 2;
                posicionesTenedores[i] = new Point(tx, ty);

                Brush tenedorColor = tenedoresOcupados[i] ? Brushes.Red : Brushes.Gray;

                g.FillRectangle(tenedorColor, tx - 5, ty - 5, 10, 10);
                g.DrawRectangle(Pens.Black, tx - 5, ty - 5, 10, 10);
                g.DrawString($"T{i}", new Font("Segoe UI", 8), Brushes.Black, tx + 6, ty - 6);
            }

            // 🔗 Dibujar líneas desde filósofos hacia tenedores que están usando
            for (int i = 0; i < 5; i++)
            {
                if (tenedoresOcupados[i])
                {
                    // El tenedor i está entre filósofo i y (i+1)%5
                    // Dibujamos línea desde el filósofo que lo está usando
                    // Verificamos cuál lo tiene asignado
                    for (int f = 0; f < 5; f++)
                    {
                        bool usaIzq = asignaciones[f, 0] == 1 && i == f;
                        bool usaDer = asignaciones[f, 1] == 1 && i == (f + 1) % 5;

                        if (usaIzq || usaDer)
                        {
                            Point pf = posicionesFilosofos[f];
                            Point pt = posicionesTenedores[i];
                            g.DrawLine(Pens.DarkRed, pf.X, pf.Y, pt.X, pt.Y);
                        }
                    }
                }
            }
        }

        private void ValidarBotonesSimulacion()
        {
            bool configuracionCompleta = modoConcurrenciaSeleccionado && modoSimulacionSeleccionado;

            // Solo se puede iniciar si la configuración está completa y no hay simulación activa
            btnIniciar.Enabled = configuracionCompleta && !simulacionActiva;

            // Solo se puede detener si la simulación está activa
            btnDetener.Enabled = simulacionActiva;
        }

        private void ActualizarControlesConfiguracion(bool habilitar)
        {
            btnSemaforo.Enabled = habilitar;
            button3.Enabled = habilitar;
            comboModoSimulacion.Enabled = habilitar;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            // 🔒 Marcar que la simulación está activa ANTES de crear los hilos
            simulacionActiva = true;

            // Inicialización de estructuras
            tenedores = new object[5];
            estados = new string[5];
            filosofos = new Filosofo[5];
            inicioSimulacion = DateTime.Now;
            ciclosEjecutados = 0;

            // Limpieza visual previa
            listBoxEventos.Items.Clear();
            dataGridViewEstado.Rows.Clear();

            // Inicialización de tenedores
            for (int i = 0; i < 5; i++)
                tenedores[i] = new object();

            // Inicialización de filósofos y estados
            for (int i = 0; i < 5; i++)
            {
                filosofos[i] = new Filosofo(i, tenedores[i], tenedores[(i + 1) % 5], this);
                estados[i] = "Pensando";
            }

            // Inicialización segura del DataGridView
            if (dataGridViewEstado.Columns.Count == 0)
            {
                dataGridViewEstado.ColumnCount = 6;
                dataGridViewEstado.Columns[0].Name = "Proceso";
                dataGridViewEstado.Columns[1].Name = "Asignación R1";
                dataGridViewEstado.Columns[2].Name = "Asignación R2";
                dataGridViewEstado.Columns[3].Name = "Necesidad R1";
                dataGridViewEstado.Columns[4].Name = "Necesidad R2";
                dataGridViewEstado.Columns[5].Name = "Estado";
            }

            for (int i = 0; i < 5; i++)
                dataGridViewEstado.Rows.Add($"P{i}", 0, 0, 1, 2, "Pensando");

            // Actualización de estado general
            ActualizarModoSimulacion(modoSimulacionActual.ToString());
            ActualizarEstadoSistema("Estable");

            // Inicio de la simulación
            foreach (var f in filosofos)
                f.Iniciar();

            // Repintado del panel
            panelSimulacion.Invalidate();

            // 🔁 Validar botones según estado actual
            ValidarBotonesSimulacion();

            // 🔒 Desactivar controles de configuración
            btnIniciar.Enabled = false;
            btnSemaforo.Enabled = false;
            button3.Enabled = false; // ← Verifica que este sea el botón de "Orden de Recursos"
            comboModoSimulacion.Enabled = false;
        }

        private void btnSemaforo_Click(object sender, EventArgs e)
        {
            modoConcurrenciaSeleccionado = true;
            modoOrdenRecursos = false;
            modoSemaforo = true;

            ValidarBotonesSimulacion();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            modoConcurrenciaSeleccionado = true;
            modoSemaforo = false;
            modoOrdenRecursos = true;

            ValidarBotonesSimulacion();
        }

        private void ActualizarEstadoSistema(string estado)
        {
            lblEstadoSistema.Invoke(new MethodInvoker(() =>
            {
                lblEstadoSistema.Text = $"Estado: {estado}";
            }));
        }


        private void ActualizarModoSimulacion(string modo)
        {
            string descripcion = "";

            switch (modo)
            {
                case "Normal":
                    descripcion = "Modo estándar: los filósofos intentan tomar los tenedores en orden sin prevención explícita.";
                    break;
                case "Agresivo":
                    descripcion = "Modo agresivo: los filósofos intentan tomar ambos tenedores sin bloquearse. Si no pueden, esperan.";
                    break;
                case "Seguro":
                    descripcion = "Modo seguro: se impone un orden global en la adquisición de recursos para evitar interbloqueos.";
                    break;
                case "Semáforo":
                    descripcion = "Modo semáforo: se usa exclusión mutua clásica para evitar conflictos entre procesos.";
                    break;
                case "Orden de Recursos":
                    descripcion = "Modo por orden de recursos: los filósofos toman los tenedores en un orden predefinido para evitar ciclos.";
                    break;
                default:
                    descripcion = "Modo desconocido.";
                    break;
            }

            lblModoSimulacionActivo.Invoke(new MethodInvoker(() =>
            {
                lblModoSimulacionActivo.Text = $" Activo: {modo}";
            }));

            lblEstadoSistema.Invoke(new MethodInvoker(() =>
            {
                lblEstadoSistema.Text = $" Estable — {descripcion}";
            }));
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            if (!simulacionPausada)
            {
                // Pausar la simulación
                simulacionPausada = true;
                btnExportarTxt.Enabled = true;
                btnDetener.Text = "Reanudar";

                ActualizarEstadoSistema("Detenida");
                listBoxEventos.Items.Add("→ Simulación pausada por el usuario");

                // 🔁 No desactivar simulación, solo pausa
                ValidarBotonesSimulacion();

                pausaSimulacion.Reset(); // Detiene todos los hilos
            }
            else
            {
                // Reanudar la simulación
                simulacionPausada = false;
                btnExportarTxt.Enabled = false;
                btnDetener.Text = "Detener";

                ActualizarEstadoSistema("Reanudada");
                listBoxEventos.Items.Add("→ Simulación reanudada por el usuario");

                pausaSimulacion.Set(); // Reanuda todos los hilos

                // 🔄 Forzar repintado visual del panel
                if (panelSimulacion.IsHandleCreated && !panelSimulacion.IsDisposed)
                {
                    panelSimulacion.Invoke(new MethodInvoker(() =>
                    {
                        panelSimulacion.Invalidate();
                    }));
                }

                ValidarBotonesSimulacion(); // ✅ Revalidar después de reanudar
            }
        }

        private void btnExportarTxt_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Title = "Guardar simulación como .TXT";
                dialogo.Filter = "Archivo de texto (*.txt)|*.txt";
                dialogo.FileName = $"simulacion_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (dialogo.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(dialogo.FileName))
                    {
                        writer.WriteLine("=== Simulación de Concurrencia ===");
                        writer.WriteLine($"Fecha: {DateTime.Now}");
                        writer.WriteLine($"Modo de simulación: {modoSimulacionActual}");
                        writer.WriteLine($"Concurrencia: {(modoSemaforo ? "Semáforo" : "Orden de Recursos")}");
                        writer.WriteLine($"Ciclos ejecutados: {ciclosEjecutados}");
                        writer.WriteLine($"Duración: {(DateTime.Now - inicioSimulacion).TotalSeconds:F2} segundos");
                        writer.WriteLine();
                        writer.WriteLine("Eventos:");
                        writer.WriteLine("----------------------------------");

                        foreach (var item in listBoxEventos.Items)
                        {
                            writer.WriteLine(item.ToString());
                        }
                    }

                    MessageBox.Show("Simulación exportada correctamente.", "Exportación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            // 🔄 Marcar que no hay simulación activa
            simulacionActiva = false;

            // 🔓 Reactivar controles de configuración
            btnSemaforo.Enabled = true;
            button3.Enabled = true; // ← Verifica que sea el botón de "Orden de Recursos"
            comboModoSimulacion.Enabled = true;

            // 🔄 Restablecer banderas de configuración
            modoConcurrenciaSeleccionado = false;
            modoSimulacionSeleccionado = false;

            // 🔁 Validar botones de simulación
            ValidarBotonesSimulacion();

            // 🧹 Limpieza visual
            listBoxEventos.Items.Clear();
            dataGridViewEstado.Rows.Clear();
            panelSimulacion.Invalidate();

            // 🔄 Reiniciar la aplicación completamente
            Application.Restart();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show("¿Seguro que deseas salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                // 🔄 Restablecer estado por seguridad
                simulacionActiva = false;
                modoConcurrenciaSeleccionado = false;
                modoSimulacionSeleccionado = false;

                // 🔁 Validar botones antes de cerrar
                ValidarBotonesSimulacion();

                Application.Exit();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Limpiar columnas solo si están vacías
            if (dataGridViewEstado.Columns.Count == 0)
            {
                dataGridViewEstado.Columns.Add("Proceso", "Proceso");
                dataGridViewEstado.Columns.Add("AsignacionR1", "Asignación R1");
                dataGridViewEstado.Columns.Add("AsignacionR2", "Asignación R2");
                dataGridViewEstado.Columns.Add("NecesidadR1", "Necesidad R1");
                dataGridViewEstado.Columns.Add("NecesidadR2", "Necesidad R2");
                dataGridViewEstado.Columns.Add("Estado", "Estado");
                dataGridViewEstado.Columns.Add("Fallidos", "Intentos Fallidos"); // ✅ nueva columna
            }

            // Limpiar filas anteriores
            dataGridViewEstado.Rows.Clear();

            // Inicializar tabla con valores base
            for (int i = 0; i < 5; i++)
            {
                dataGridViewEstado.Rows.Add($"P{i}", 0, 0, 1, 2, "Inactivo", 0);
            }
        }

        private void lblLogEventos_Click(object sender, EventArgs e)
        {

        }

        private void lblEstadoSistema_Click(object sender, EventArgs e)
        {

        }
        // Agrega este método en la clase Form1 para corregir el error CS1061
        private void Form1_Load(object sender, EventArgs e)
        {
            comboModoSimulacion.SelectedIndex = -1; // Asegura que no haya selección inicial
            btnIniciar.Enabled = false;
            btnDetener.Enabled = false;
            modoConcurrenciaSeleccionado = false;
            modoSimulacionSeleccionado = false;
            btnExportarTxt.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void lblTiempoEjecucion_Click(object sender, EventArgs e)
        {

        }

        private void comboModoSimulacion_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}

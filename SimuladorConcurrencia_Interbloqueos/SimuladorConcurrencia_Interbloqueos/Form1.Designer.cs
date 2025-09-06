namespace SimuladorConcurrencia_Interbloqueos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lblTituloEstadoSistema = new System.Windows.Forms.Label();
            this.EstadoSistema = new System.Windows.Forms.Label();
            this.lblEstadoSistema = new System.Windows.Forms.Label();
            this.panelSimulacion = new System.Windows.Forms.Panel();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnSemaforo = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dataGridViewEstado = new System.Windows.Forms.DataGridView();
            this.listBoxEventos = new System.Windows.Forms.ListBox();
            this.lblLogEventos = new System.Windows.Forms.Label();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.lblTituloModoSimulacion = new System.Windows.Forms.Label();
            this.lblTituloTiempoEjecucion = new System.Windows.Forms.Label();
            this.lblTiempoEjecucion = new System.Windows.Forms.Label();
            this.lblTituloCiclosEjecutados = new System.Windows.Forms.Label();
            this.lblCotadorCiclos = new System.Windows.Forms.Label();
            this.comboModoSimulacion = new System.Windows.Forms.ComboBox();
            this.lblTituloModoSimulacionActivo = new System.Windows.Forms.Label();
            this.lblModoSimulacionActivo = new System.Windows.Forms.Label();
            this.btnDetener = new System.Windows.Forms.Button();
            this.btnExportarTxt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEstado)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(179, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(803, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Simulador de Concurrencia y Prevencion de Interbloqueos";
            // 
            // lblTituloEstadoSistema
            // 
            this.lblTituloEstadoSistema.AutoSize = true;
            this.lblTituloEstadoSistema.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloEstadoSistema.Location = new System.Drawing.Point(18, 86);
            this.lblTituloEstadoSistema.Name = "lblTituloEstadoSistema";
            this.lblTituloEstadoSistema.Size = new System.Drawing.Size(258, 22);
            this.lblTituloEstadoSistema.TabIndex = 1;
            this.lblTituloEstadoSistema.Text = "Estado general del sistema:";
            // 
            // EstadoSistema
            // 
            this.EstadoSistema.AutoSize = true;
            this.EstadoSistema.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EstadoSistema.Location = new System.Drawing.Point(587, 122);
            this.EstadoSistema.Name = "EstadoSistema";
            this.EstadoSistema.Size = new System.Drawing.Size(0, 20);
            this.EstadoSistema.TabIndex = 2;
            // 
            // lblEstadoSistema
            // 
            this.lblEstadoSistema.AutoSize = true;
            this.lblEstadoSistema.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoSistema.Location = new System.Drawing.Point(282, 88);
            this.lblEstadoSistema.Name = "lblEstadoSistema";
            this.lblEstadoSistema.Size = new System.Drawing.Size(21, 20);
            this.lblEstadoSistema.TabIndex = 3;
            this.lblEstadoSistema.Text = "...";
            this.lblEstadoSistema.Click += new System.EventHandler(this.lblEstadoSistema_Click);
            // 
            // panelSimulacion
            // 
            this.panelSimulacion.Location = new System.Drawing.Point(329, 212);
            this.panelSimulacion.Name = "panelSimulacion";
            this.panelSimulacion.Size = new System.Drawing.Size(486, 311);
            this.panelSimulacion.TabIndex = 4;
            this.panelSimulacion.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSimulacion_Paint);
            // 
            // btnIniciar
            // 
            this.btnIniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.Location = new System.Drawing.Point(415, 150);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(111, 42);
            this.btnIniciar.TabIndex = 5;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnSemaforo
            // 
            this.btnSemaforo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSemaforo.Location = new System.Drawing.Point(89, 221);
            this.btnSemaforo.Name = "btnSemaforo";
            this.btnSemaforo.Size = new System.Drawing.Size(121, 42);
            this.btnSemaforo.TabIndex = 6;
            this.btnSemaforo.Text = "Semaforo";
            this.btnSemaforo.UseVisualStyleBackColor = true;
            this.btnSemaforo.Click += new System.EventHandler(this.btnSemaforo_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(39, 280);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(237, 42);
            this.button3.TabIndex = 7;
            this.button3.Text = "Orden de Recursos";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // dataGridViewEstado
            // 
            this.dataGridViewEstado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEstado.Location = new System.Drawing.Point(75, 529);
            this.dataGridViewEstado.Name = "dataGridViewEstado";
            this.dataGridViewEstado.RowHeadersWidth = 51;
            this.dataGridViewEstado.RowTemplate.Height = 24;
            this.dataGridViewEstado.Size = new System.Drawing.Size(787, 251);
            this.dataGridViewEstado.TabIndex = 14;
            this.dataGridViewEstado.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // listBoxEventos
            // 
            this.listBoxEventos.FormattingEnabled = true;
            this.listBoxEventos.ItemHeight = 16;
            this.listBoxEventos.Location = new System.Drawing.Point(925, 508);
            this.listBoxEventos.Name = "listBoxEventos";
            this.listBoxEventos.Size = new System.Drawing.Size(195, 276);
            this.listBoxEventos.TabIndex = 15;
            // 
            // lblLogEventos
            // 
            this.lblLogEventos.AutoSize = true;
            this.lblLogEventos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogEventos.Location = new System.Drawing.Point(952, 474);
            this.lblLogEventos.Name = "lblLogEventos";
            this.lblLogEventos.Size = new System.Drawing.Size(137, 20);
            this.lblLogEventos.TabIndex = 16;
            this.lblLogEventos.Text = "Log de eventos";
            this.lblLogEventos.Click += new System.EventHandler(this.lblLogEventos_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReiniciar.Location = new System.Drawing.Point(39, 811);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(137, 45);
            this.btnReiniciar.TabIndex = 17;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Location = new System.Drawing.Point(1006, 811);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(114, 45);
            this.btnSalir.TabIndex = 18;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // lblTituloModoSimulacion
            // 
            this.lblTituloModoSimulacion.AutoSize = true;
            this.lblTituloModoSimulacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloModoSimulacion.Location = new System.Drawing.Point(35, 367);
            this.lblTituloModoSimulacion.Name = "lblTituloModoSimulacion";
            this.lblTituloModoSimulacion.Size = new System.Drawing.Size(237, 20);
            this.lblTituloModoSimulacion.TabIndex = 19;
            this.lblTituloModoSimulacion.Text = "Elegir modo de simulacion:";
            // 
            // lblTituloTiempoEjecucion
            // 
            this.lblTituloTiempoEjecucion.AutoSize = true;
            this.lblTituloTiempoEjecucion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloTiempoEjecucion.Location = new System.Drawing.Point(890, 367);
            this.lblTituloTiempoEjecucion.Name = "lblTituloTiempoEjecucion";
            this.lblTituloTiempoEjecucion.Size = new System.Drawing.Size(188, 20);
            this.lblTituloTiempoEjecucion.TabIndex = 21;
            this.lblTituloTiempoEjecucion.Text = "Tiempo de ejecucion:";
            // 
            // lblTiempoEjecucion
            // 
            this.lblTiempoEjecucion.AutoSize = true;
            this.lblTiempoEjecucion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempoEjecucion.Location = new System.Drawing.Point(979, 387);
            this.lblTiempoEjecucion.Name = "lblTiempoEjecucion";
            this.lblTiempoEjecucion.Size = new System.Drawing.Size(21, 20);
            this.lblTiempoEjecucion.TabIndex = 22;
            this.lblTiempoEjecucion.Text = "...";
            this.lblTiempoEjecucion.Click += new System.EventHandler(this.lblTiempoEjecucion_Click);
            // 
            // lblTituloCiclosEjecutados
            // 
            this.lblTituloCiclosEjecutados.AutoSize = true;
            this.lblTituloCiclosEjecutados.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloCiclosEjecutados.Location = new System.Drawing.Point(911, 302);
            this.lblTituloCiclosEjecutados.Name = "lblTituloCiclosEjecutados";
            this.lblTituloCiclosEjecutados.Size = new System.Drawing.Size(167, 20);
            this.lblTituloCiclosEjecutados.TabIndex = 23;
            this.lblTituloCiclosEjecutados.Text = "Ciclos Ejecutados:";
            // 
            // lblCotadorCiclos
            // 
            this.lblCotadorCiclos.AutoSize = true;
            this.lblCotadorCiclos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCotadorCiclos.Location = new System.Drawing.Point(978, 322);
            this.lblCotadorCiclos.Name = "lblCotadorCiclos";
            this.lblCotadorCiclos.Size = new System.Drawing.Size(21, 20);
            this.lblCotadorCiclos.TabIndex = 24;
            this.lblCotadorCiclos.Text = "...";
            // 
            // comboModoSimulacion
            // 
            this.comboModoSimulacion.FormattingEnabled = true;
            this.comboModoSimulacion.Items.AddRange(new object[] {
            "Normal",
            "Agresivo",
            "Seguro",
            "Sin Prevencion"});
            this.comboModoSimulacion.Location = new System.Drawing.Point(62, 403);
            this.comboModoSimulacion.Name = "comboModoSimulacion";
            this.comboModoSimulacion.Size = new System.Drawing.Size(176, 24);
            this.comboModoSimulacion.TabIndex = 25;
            this.comboModoSimulacion.SelectedIndexChanged += new System.EventHandler(this.comboModoSimulacion_SelectedIndexChanged_1);
            // 
            // lblTituloModoSimulacionActivo
            // 
            this.lblTituloModoSimulacionActivo.AutoSize = true;
            this.lblTituloModoSimulacionActivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloModoSimulacionActivo.Location = new System.Drawing.Point(896, 232);
            this.lblTituloModoSimulacionActivo.Name = "lblTituloModoSimulacionActivo";
            this.lblTituloModoSimulacionActivo.Size = new System.Drawing.Size(182, 20);
            this.lblTituloModoSimulacionActivo.TabIndex = 26;
            this.lblTituloModoSimulacionActivo.Text = "Modo de simulacion:";
            // 
            // lblModoSimulacionActivo
            // 
            this.lblModoSimulacionActivo.AutoSize = true;
            this.lblModoSimulacionActivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModoSimulacionActivo.Location = new System.Drawing.Point(978, 252);
            this.lblModoSimulacionActivo.Name = "lblModoSimulacionActivo";
            this.lblModoSimulacionActivo.Size = new System.Drawing.Size(21, 20);
            this.lblModoSimulacionActivo.TabIndex = 27;
            this.lblModoSimulacionActivo.Text = "...";
            // 
            // btnDetener
            // 
            this.btnDetener.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetener.Location = new System.Drawing.Point(591, 150);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(154, 42);
            this.btnDetener.TabIndex = 28;
            this.btnDetener.Text = "Detener";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            // 
            // btnExportarTxt
            // 
            this.btnExportarTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportarTxt.Location = new System.Drawing.Point(505, 811);
            this.btnExportarTxt.Name = "btnExportarTxt";
            this.btnExportarTxt.Size = new System.Drawing.Size(181, 45);
            this.btnExportarTxt.TabIndex = 29;
            this.btnExportarTxt.Text = "Exportar TXT";
            this.btnExportarTxt.UseVisualStyleBackColor = true;
            this.btnExportarTxt.Click += new System.EventHandler(this.btnExportarTxt_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 873);
            this.Controls.Add(this.btnExportarTxt);
            this.Controls.Add(this.btnDetener);
            this.Controls.Add(this.lblModoSimulacionActivo);
            this.Controls.Add(this.lblTituloModoSimulacionActivo);
            this.Controls.Add(this.comboModoSimulacion);
            this.Controls.Add(this.lblCotadorCiclos);
            this.Controls.Add(this.lblTituloCiclosEjecutados);
            this.Controls.Add(this.lblTiempoEjecucion);
            this.Controls.Add(this.lblTituloTiempoEjecucion);
            this.Controls.Add(this.lblTituloModoSimulacion);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.lblLogEventos);
            this.Controls.Add(this.listBoxEventos);
            this.Controls.Add(this.dataGridViewEstado);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnSemaforo);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.panelSimulacion);
            this.Controls.Add(this.lblEstadoSistema);
            this.Controls.Add(this.EstadoSistema);
            this.Controls.Add(this.lblTituloEstadoSistema);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEstado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void BtnReiniciar_Click(object sender, System.EventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTituloEstadoSistema;
        private System.Windows.Forms.Label EstadoSistema;
        private System.Windows.Forms.Label lblEstadoSistema;
        private System.Windows.Forms.Panel panelSimulacion;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnSemaforo;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dataGridViewEstado;
        private System.Windows.Forms.ListBox listBoxEventos;
        private System.Windows.Forms.Label lblLogEventos;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblTituloModoSimulacion;
        private System.Windows.Forms.Label lblTituloTiempoEjecucion;
        private System.Windows.Forms.Label lblTiempoEjecucion;
        private System.Windows.Forms.Label lblTituloCiclosEjecutados;
        private System.Windows.Forms.Label lblCotadorCiclos;
        private System.Windows.Forms.ComboBox comboModoSimulacion;
        private System.Windows.Forms.Label lblTituloModoSimulacionActivo;
        private System.Windows.Forms.Label lblModoSimulacionActivo;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Button btnExportarTxt;
    }
}
#endregion
namespace PDV
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.MenuPrincipal = new System.Windows.Forms.MenuStrip();
            this.MenuCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuFuncionários = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuClientes = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuUsuários = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuFornecedor = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuProduto = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuProdutos = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuEstoque = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuMovimentações = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuLançarVendas = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuFluxodeCaixa = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuEntradaSaídas = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuDespesas = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuRelatórios = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuProdutosRel = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuVendasRel = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuMovimentaçãoRel = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuEntradasSaídasRel = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuDespesasRel = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuSair = new System.Windows.Forms.ToolStripMenuItem();
            this.img04 = new System.Windows.Forms.PictureBox();
            this.img03 = new System.Windows.Forms.PictureBox();
            this.img02 = new System.Windows.Forms.PictureBox();
            this.img01 = new System.Windows.Forms.PictureBox();
            this.MenuPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img04)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.img03)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.img02)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.img01)).BeginInit();
            this.SuspendLayout();
            // 
            // MenuPrincipal
            // 
            this.MenuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuCadastro,
            this.MenuProduto,
            this.MenuMovimentações,
            this.MenuRelatórios,
            this.MenuSair});
            this.MenuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.MenuPrincipal.Name = "MenuPrincipal";
            this.MenuPrincipal.Size = new System.Drawing.Size(1077, 24);
            this.MenuPrincipal.TabIndex = 0;
            this.MenuPrincipal.Text = "menuStrip1";
            // 
            // MenuCadastro
            // 
            this.MenuCadastro.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuFuncionários,
            this.MenuClientes,
            this.MenuUsuários,
            this.MenuFornecedor});
            this.MenuCadastro.Font = new System.Drawing.Font("Cardium B SemBd", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuCadastro.Name = "MenuCadastro";
            this.MenuCadastro.Size = new System.Drawing.Size(81, 20);
            this.MenuCadastro.Text = "Cadastros";
            // 
            // MenuFuncionários
            // 
            this.MenuFuncionários.Name = "MenuFuncionários";
            this.MenuFuncionários.Size = new System.Drawing.Size(148, 22);
            this.MenuFuncionários.Text = "Funcionarios";
            this.MenuFuncionários.Click += new System.EventHandler(this.MenuFuncionários_Click);
            // 
            // MenuClientes
            // 
            this.MenuClientes.Name = "MenuClientes";
            this.MenuClientes.Size = new System.Drawing.Size(148, 22);
            this.MenuClientes.Text = "Clientes";
            // 
            // MenuUsuários
            // 
            this.MenuUsuários.Name = "MenuUsuários";
            this.MenuUsuários.Size = new System.Drawing.Size(148, 22);
            this.MenuUsuários.Text = "Usuários";
            // 
            // MenuFornecedor
            // 
            this.MenuFornecedor.Name = "MenuFornecedor";
            this.MenuFornecedor.Size = new System.Drawing.Size(148, 22);
            this.MenuFornecedor.Text = "Fornecedor";
            // 
            // MenuProduto
            // 
            this.MenuProduto.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuProdutos,
            this.MenuEstoque});
            this.MenuProduto.Font = new System.Drawing.Font("Cardium B SemBd", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuProduto.Name = "MenuProduto";
            this.MenuProduto.Size = new System.Drawing.Size(72, 20);
            this.MenuProduto.Text = "Produtos";
            // 
            // MenuProdutos
            // 
            this.MenuProdutos.Name = "MenuProdutos";
            this.MenuProdutos.Size = new System.Drawing.Size(127, 22);
            this.MenuProdutos.Text = "Produtos";
            // 
            // MenuEstoque
            // 
            this.MenuEstoque.Name = "MenuEstoque";
            this.MenuEstoque.Size = new System.Drawing.Size(127, 22);
            this.MenuEstoque.Text = "Estoque";
            // 
            // MenuMovimentações
            // 
            this.MenuMovimentações.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuLançarVendas,
            this.MenuFluxodeCaixa,
            this.MenuEntradaSaídas,
            this.MenuDespesas});
            this.MenuMovimentações.Font = new System.Drawing.Font("Cardium B SemBd", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuMovimentações.Name = "MenuMovimentações";
            this.MenuMovimentações.Size = new System.Drawing.Size(112, 20);
            this.MenuMovimentações.Text = "Movimentações";
            // 
            // MenuLançarVendas
            // 
            this.MenuLançarVendas.Name = "MenuLançarVendas";
            this.MenuLançarVendas.Size = new System.Drawing.Size(170, 22);
            this.MenuLançarVendas.Text = "Lançar Vendas";
            // 
            // MenuFluxodeCaixa
            // 
            this.MenuFluxodeCaixa.Name = "MenuFluxodeCaixa";
            this.MenuFluxodeCaixa.Size = new System.Drawing.Size(170, 22);
            this.MenuFluxodeCaixa.Text = "Fluxo de Caixa";
            // 
            // MenuEntradaSaídas
            // 
            this.MenuEntradaSaídas.Name = "MenuEntradaSaídas";
            this.MenuEntradaSaídas.Size = new System.Drawing.Size(170, 22);
            this.MenuEntradaSaídas.Text = "Entrada / Saída";
            // 
            // MenuDespesas
            // 
            this.MenuDespesas.Name = "MenuDespesas";
            this.MenuDespesas.Size = new System.Drawing.Size(170, 22);
            this.MenuDespesas.Text = "Despesas";
            // 
            // MenuRelatórios
            // 
            this.MenuRelatórios.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuProdutosRel,
            this.MenuVendasRel,
            this.MenuMovimentaçãoRel,
            this.MenuEntradasSaídasRel,
            this.MenuDespesasRel});
            this.MenuRelatórios.Font = new System.Drawing.Font("Cardium B SemBd", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuRelatórios.Name = "MenuRelatórios";
            this.MenuRelatórios.Size = new System.Drawing.Size(79, 20);
            this.MenuRelatórios.Text = "Relatórios";
            // 
            // MenuProdutosRel
            // 
            this.MenuProdutosRel.Name = "MenuProdutosRel";
            this.MenuProdutosRel.Size = new System.Drawing.Size(182, 22);
            this.MenuProdutosRel.Text = "Produtos";
            // 
            // MenuVendasRel
            // 
            this.MenuVendasRel.Name = "MenuVendasRel";
            this.MenuVendasRel.Size = new System.Drawing.Size(182, 22);
            this.MenuVendasRel.Text = "Vendas";
            // 
            // MenuMovimentaçãoRel
            // 
            this.MenuMovimentaçãoRel.Name = "MenuMovimentaçãoRel";
            this.MenuMovimentaçãoRel.Size = new System.Drawing.Size(182, 22);
            this.MenuMovimentaçãoRel.Text = "Movimentação";
            // 
            // MenuEntradasSaídasRel
            // 
            this.MenuEntradasSaídasRel.Name = "MenuEntradasSaídasRel";
            this.MenuEntradasSaídasRel.Size = new System.Drawing.Size(182, 22);
            this.MenuEntradasSaídasRel.Text = "Entradas / Saídas";
            // 
            // MenuDespesasRel
            // 
            this.MenuDespesasRel.Name = "MenuDespesasRel";
            this.MenuDespesasRel.Size = new System.Drawing.Size(182, 22);
            this.MenuDespesasRel.Text = "Despesas";
            // 
            // MenuSair
            // 
            this.MenuSair.Font = new System.Drawing.Font("Cardium B SemBd", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuSair.Name = "MenuSair";
            this.MenuSair.Size = new System.Drawing.Size(43, 20);
            this.MenuSair.Text = "Sair";
            this.MenuSair.Click += new System.EventHandler(this.MenuSair_Click);
            // 
            // img04
            // 
            this.img04.Image = global::PDV.Properties.Resources.Increase;
            this.img04.Location = new System.Drawing.Point(777, 250);
            this.img04.Name = "img04";
            this.img04.Size = new System.Drawing.Size(242, 206);
            this.img04.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img04.TabIndex = 4;
            this.img04.TabStop = false;
            // 
            // img03
            // 
            this.img03.Image = global::PDV.Properties.Resources.Shopping_Basket;
            this.img03.Location = new System.Drawing.Point(529, 250);
            this.img03.Name = "img03";
            this.img03.Size = new System.Drawing.Size(242, 206);
            this.img03.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img03.TabIndex = 3;
            this.img03.TabStop = false;
            // 
            // img02
            // 
            this.img02.Image = global::PDV.Properties.Resources.Fund_Accounting_1;
            this.img02.Location = new System.Drawing.Point(281, 250);
            this.img02.Name = "img02";
            this.img02.Size = new System.Drawing.Size(242, 206);
            this.img02.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img02.TabIndex = 2;
            this.img02.TabStop = false;
            // 
            // img01
            // 
            this.img01.Image = global::PDV.Properties.Resources.Checkout;
            this.img01.Location = new System.Drawing.Point(33, 250);
            this.img01.Name = "img01";
            this.img01.Size = new System.Drawing.Size(242, 206);
            this.img01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img01.TabIndex = 1;
            this.img01.TabStop = false;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1077, 489);
            this.Controls.Add(this.img04);
            this.Controls.Add(this.img03);
            this.Controls.Add(this.img02);
            this.Controls.Add(this.img01);
            this.Controls.Add(this.MenuPrincipal);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MenuPrincipal;
            this.Name = "frmPrincipal";
            this.Text = "Principal";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.MenuPrincipal.ResumeLayout(false);
            this.MenuPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.img04)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.img03)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.img02)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.img01)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip MenuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem MenuCadastro;
        private System.Windows.Forms.ToolStripMenuItem MenuProduto;
        private System.Windows.Forms.ToolStripMenuItem MenuMovimentações;
        private System.Windows.Forms.ToolStripMenuItem MenuRelatórios;
        private System.Windows.Forms.ToolStripMenuItem MenuSair;
        private System.Windows.Forms.PictureBox img01;
        private System.Windows.Forms.PictureBox img02;
        private System.Windows.Forms.PictureBox img03;
        private System.Windows.Forms.PictureBox img04;
        private System.Windows.Forms.ToolStripMenuItem MenuFuncionários;
        private System.Windows.Forms.ToolStripMenuItem MenuClientes;
        private System.Windows.Forms.ToolStripMenuItem MenuUsuários;
        private System.Windows.Forms.ToolStripMenuItem MenuFornecedor;
        private System.Windows.Forms.ToolStripMenuItem MenuProdutos;
        private System.Windows.Forms.ToolStripMenuItem MenuFluxodeCaixa;
        private System.Windows.Forms.ToolStripMenuItem MenuLançarVendas;
        private System.Windows.Forms.ToolStripMenuItem MenuEntradaSaídas;
        private System.Windows.Forms.ToolStripMenuItem MenuDespesas;
        private System.Windows.Forms.ToolStripMenuItem MenuProdutosRel;
        private System.Windows.Forms.ToolStripMenuItem MenuVendasRel;
        private System.Windows.Forms.ToolStripMenuItem MenuMovimentaçãoRel;
        private System.Windows.Forms.ToolStripMenuItem MenuEntradasSaídasRel;
        private System.Windows.Forms.ToolStripMenuItem MenuDespesasRel;
        private System.Windows.Forms.ToolStripMenuItem MenuEstoque;
    }
}


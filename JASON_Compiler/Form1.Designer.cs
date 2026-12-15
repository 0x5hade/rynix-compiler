using System.Drawing;
using System.Windows.Forms;

namespace JASON_Compiler
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnscan = new Button();
            rtbCode = new RichTextBox();
            dgvTokens = new DataGridView();
            lstErrors = new ListBox();
            treeParse = new TreeView();
            lblCode = new Label();
            lblTokens = new Label();
            lblParseTree = new Label();
            lblErrors = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTokens).BeginInit();
            SuspendLayout();
            // 
            // btnscan
            // 
            btnscan.Location = new Point(12, 690);
            btnscan.Name = "btnscan";
            btnscan.Size = new Size(330, 42);
            btnscan.TabIndex = 0;
            btnscan.Text = "Scan + Parse";
            btnscan.UseVisualStyleBackColor = true;
            btnscan.Click += button1_Click;
            // 
            // rtbCode
            // 
            rtbCode.Location = new Point(12, 34);
            rtbCode.Name = "rtbCode";
            rtbCode.Size = new Size(330, 640);
            rtbCode.TabIndex = 1;
            rtbCode.Text = "";
            // 
            // dgvTokens
            // 
            dgvTokens.AllowUserToAddRows = false;
            dgvTokens.AllowUserToDeleteRows = false;
            dgvTokens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTokens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTokens.Columns.Add("Lexeme", "Lexeme");
            dgvTokens.Columns.Add("Type", "Token Type");
            dgvTokens.Location = new Point(360, 34);
            dgvTokens.Name = "dgvTokens";
            dgvTokens.ReadOnly = true;
            dgvTokens.RowHeadersWidth = 25;
            dgvTokens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTokens.Size = new Size(430, 290);
            dgvTokens.TabIndex = 2;
            // 
            // treeParse
            // 
            treeParse.Location = new Point(360, 365);
            treeParse.Name = "treeParse";
            treeParse.Size = new Size(430, 367);
            treeParse.TabIndex = 3;
            // 
            // lstErrors
            // 
            lstErrors.FormattingEnabled = true;
            lstErrors.HorizontalScrollbar = true;
            lstErrors.ItemHeight = 20;
            lstErrors.Location = new Point(805, 34);
            lstErrors.Name = "lstErrors";
            lstErrors.Size = new Size(430, 696);
            lstErrors.TabIndex = 4;
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Location = new Point(12, 9);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(82, 20);
            lblCode.TabIndex = 5;
            lblCode.Text = "Rynix Code";
            // 
            // lblTokens
            // 
            lblTokens.AutoSize = true;
            lblTokens.Location = new Point(360, 9);
            lblTokens.Name = "lblTokens";
            lblTokens.Size = new Size(125, 20);
            lblTokens.TabIndex = 6;
            lblTokens.Text = "Lexeme-to-Token Table";
            // 
            // lblParseTree
            // 
            lblParseTree.AutoSize = true;
            lblParseTree.Location = new Point(360, 340);
            lblParseTree.Name = "lblParseTree";
            lblParseTree.Size = new Size(77, 20);
            lblParseTree.TabIndex = 7;
            lblParseTree.Text = "Parse Tree";
            // 
            // lblErrors
            // 
            lblErrors.AutoSize = true;
            lblErrors.Location = new Point(805, 9);
            lblErrors.Name = "lblErrors";
            lblErrors.Size = new Size(74, 20);
            lblErrors.TabIndex = 8;
            lblErrors.Text = "Errors List";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 750);
            Controls.Add(lblErrors);
            Controls.Add(lblParseTree);
            Controls.Add(lblTokens);
            Controls.Add(lblCode);
            Controls.Add(lstErrors);
            Controls.Add(treeParse);
            Controls.Add(dgvTokens);
            Controls.Add(rtbCode);
            Controls.Add(btnscan);
            MinimumSize = new Size(1268, 797);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rynix Compiler";
            ((System.ComponentModel.ISupportInitialize)dgvTokens).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnscan;
        private RichTextBox rtbCode;
        private DataGridView dgvTokens;
        private ListBox lstErrors;
        private TreeView treeParse;
        private Label lblCode;
        private Label lblTokens;
        private Label lblParseTree;
        private Label lblErrors;
    }
}

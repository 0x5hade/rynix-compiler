using System;
using System.Windows.Forms;

namespace JASON_Compiler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Runs both phases: scanning first, then parsing the generated tokens.
        private void button1_Click(object sender, EventArgs e)
        {
            dgvTokens.Rows.Clear();
            lstErrors.Items.Clear();
            treeParse.Nodes.Clear();
            Errors.Error_List.Clear();

            // 1. Scanning phase
            Scanner scanner = new Scanner(rtbCode.Text);
            scanner.Scan();

            foreach (Token token in scanner.Tokens)
            {
                dgvTokens.Rows.Add(token.Lexeme, token.TokenType.ToString());
            }

            // 2. Parsing phase
            // The parser receives the tokens produced by this scanner run.
            Parser parser = new Parser();
            Node parseRoot = parser.StartParsing(scanner.Tokens);

            if (parseRoot != null && scanner.Errors.Count == 0 && Errors.Error_List.Count == 0)
            {
                SemanticAnalyzer semanticAnalyzer = new SemanticAnalyzer();
                semanticAnalyzer.StartSemanticAnalysis(parseRoot);
            }

            // 3. Show lexical and syntax errors in the same list.
            foreach (string error in scanner.Errors)
            {
                lstErrors.Items.Add("Lexical Error: " + error);
            }

            foreach (string error in Errors.Error_List)
            {
                lstErrors.Items.Add(error);
            }

            if (lstErrors.Items.Count == 0)
            {
                lstErrors.Items.Add("No lexical or parsing errors.");
            }

            // 4. Convert the parser's Node tree to a WinForms TreeView tree.
            if (parseRoot != null)
            {
                treeParse.Nodes.Add(Parser.PrintParseTree(parseRoot));
                treeParse.ExpandAll();
            }
        }
    }
}

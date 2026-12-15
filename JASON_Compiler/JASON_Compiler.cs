using System.Collections.Generic;

namespace JASON_Compiler
{
    public static class JASON_Compiler
    {
        internal static Scanner Jason_Scanner;
        public static Parser Jason_Parser = new Parser();
        internal static List<Token> TokenStream = new List<Token>();
        public static Node treeroot;

        public static void Start_Compiling(string SourceCode)
        {
            Errors.Error_List.Clear();

            Jason_Scanner = new Scanner(SourceCode);
            Jason_Scanner.Scan();

            TokenStream = Jason_Scanner.Tokens;
            Jason_Parser.StartParsing(TokenStream);
            treeroot = Jason_Parser.root;
        }
    }
}

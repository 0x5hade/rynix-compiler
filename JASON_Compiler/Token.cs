using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JASON_Compiler
{
    public class Token
    {
        public TokenType Type { get; set; }
        // Compatibility alias expected by the existing parser template.
        public TokenType TokenType { get { return Type; } set { Type = value; } }
        public string Lexeme { get; set; }
        public Token(TokenType type, string lexeme)
        {
            Type = type;
            Lexeme = lexeme;
        }
    }
}

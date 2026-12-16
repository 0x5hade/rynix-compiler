using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace JASON_Compiler
{
    internal class Scanner
    {

        private readonly string source;
        private int position = 0;


        private readonly string identifierRE = "[A-Za-z_][A-Za-z0-9_]*";
        private readonly string floatRE = @"[0-9]+\.[0-9]+";
        private readonly string integerRE = "[0-9]+"; 
        private readonly string booleanRE = @"\b(true|false)\b";
        private readonly string charRE = @"'[^'\r\n]'";
        private readonly string stringRE = "\"[^\"\r\n]*\"";
        private readonly string singleLineCommentRE = @"//[^\r\n]*";
        private readonly string multiLineCommentRE = @"/\*[\d\D]*?\*/";
        private readonly string assignRE = @"=";
        private readonly string rangeRE = @"\.\.";
        private readonly string errorRE = @"([@#$]+[A-Za-z0-9_]*|[0-9]+[A-Za-z_][A-Za-z0-9_]*)";

        // Arithmetic Operators
        private readonly string plusRE = @"\+";
        private readonly string minusRE = @"-";
        private readonly string multiplyRE = @"\*";
        private readonly string divideRE = @"/";
        private readonly string modRE = @"%";

        // Comparison Operators
        private readonly string lessThanRE = @"<";
        private readonly string greaterThanRE = @">";
        private readonly string lessThanOrEqualRE = @"<=";
        private readonly string greaterThanOrEqualRE = @">=";
        private readonly string equalRE = @"==";
        private readonly string notEqualRE = @"!=";


        // Delimiters
        private readonly string leftParenthesisRE = @"\(";
        private readonly string rightParenthesisRE = @"\)";
        private readonly string leftBraceRE = @"\{";
        private readonly string rightBraceRE = @"\}";
        private readonly string leftBracketRE = @"\[";
        private readonly string rightBracketRE = @"\]";
        private readonly string dotRE = @"\.";
        private readonly string semicolonRE = @";";
        private readonly string commaRE = @",";
        private readonly string colonRE = @":";

        // Keywords
        private readonly string varRE = @"\bvar\b";
        private readonly string valRE = @"\bval\b";
        private readonly string funRE = @"\bfun\b";
        private readonly string classRE = @"\bclass\b";
        private readonly string ifRE = @"\bif\b";
        private readonly string elseRE = @"\belse\b";
        private readonly string whileRE = @"\bwhile\b";
        private readonly string forRE = @"\bfor\b";
        private readonly string inRE = @"\bin\b";
        private readonly string returnRE = @"\breturn\b";
        private readonly string nullRE = @"\bnull\b";
        private readonly string newRE = @"\bnew\b";
        private readonly string printRE = @"\bprint\b";
        private readonly string inputRE = @"\binput\b";
        private readonly string breakRE = @"\bbreak\b";
        private readonly string continueRE = @"\bcontinue\b";
        private readonly string initRE = @"\binit\b";

        // Data Types
        private readonly string intRE = @"\bInt\b";
        private readonly string floatTypeRE = @"\bFloat\b";
        private readonly string stringTypeRE = @"\bString\b";
        private readonly string boolRE = @"\bBool\b";
        private readonly string charTypeRE = @"\bChar\b";
        private readonly string arrayRE = @"\bArray\b";
        private readonly string voidRE = @"\bVoid\b";



        public List<Token> Tokens = new List<Token>();
        public List<string> Errors = new List<string>();

        public Scanner(string source)
        {
            this.source = source;
        }

        private bool TryMatch(string pattern, TokenType type)
        {
            Match match = Regex.Match(source.Substring(position), pattern);

            if (match.Success && match.Index == 0)
            {
                Tokens.Add(new Token(type, match.Value));
                position += match.Length;
                return true;
            }

            return false;
        }

        private bool TryMatchError()
        {
            Match match = Regex.Match(source.Substring(position), errorRE);

            if (match.Success && match.Index == 0)
            {
                Errors.Add(match.Value);
                position += match.Length;
                return true;
            }

            return false;
        }


        public void Scan()
        {
            while (position < source.Length)
            {
                //skipping whitespaces
                if (char.IsWhiteSpace(source[position]))
                {
                    position++;
                    continue;
                }

                // Single Line Comment
                if (TryMatch(singleLineCommentRE, TokenType.SingleLineComment)) continue;

                // Multi-line Comment
                if (TryMatch(multiLineCommentRE, TokenType.MultiLineComment)) continue;

                // String
                if (TryMatch(stringRE, TokenType.String)) continue;
                
                // Char
                if (TryMatch(charRE, TokenType.Char)) continue;

                // Boolean
                if (TryMatch(booleanRE, TokenType.Boolean)) continue;

                // Data Types
                if (TryMatch(intRE, TokenType.Int)) continue;
                if (TryMatch(floatTypeRE, TokenType.FloatType)) continue;
                if (TryMatch(stringTypeRE, TokenType.StringType)) continue;
                if (TryMatch(boolRE, TokenType.Bool)) continue;
                if (TryMatch(charTypeRE, TokenType.CharType)) continue;
                if (TryMatch(arrayRE, TokenType.Array)) continue;
                if (TryMatch(voidRE, TokenType.Void)) continue;

                // Keywords
                if (TryMatch(varRE, TokenType.Var)) continue;
                if (TryMatch(valRE, TokenType.Val)) continue;
                if (TryMatch(funRE, TokenType.Fun)) continue;
                if (TryMatch(classRE, TokenType.Class)) continue;
                if (TryMatch(ifRE, TokenType.If)) continue;
                if (TryMatch(elseRE, TokenType.Else)) continue;
                if (TryMatch(whileRE, TokenType.While)) continue;
                if (TryMatch(forRE, TokenType.For)) continue;
                if (TryMatch(inRE, TokenType.In)) continue;
                if (TryMatch(returnRE, TokenType.Return)) continue;
                if (TryMatch(nullRE, TokenType.Null)) continue;
                if (TryMatch(newRE, TokenType.New)) continue;
                if (TryMatch(printRE, TokenType.Print)) continue;
                if (TryMatch(inputRE, TokenType.Input)) continue;
                if (TryMatch(breakRE, TokenType.Break)) continue;
                if (TryMatch(continueRE, TokenType.Continue)) continue;
                if (TryMatch(initRE, TokenType.Init)) continue;


                // Range
                if (TryMatch(rangeRE, TokenType.Range)) continue;

                // Comparison Operators
                if (TryMatch(lessThanOrEqualRE, TokenType.LessThanOrEqualOp)) continue;
                if (TryMatch(greaterThanOrEqualRE, TokenType.GreaterThanOrEqualOp)) continue;
                if (TryMatch(equalRE, TokenType.EqualOp)) continue;
                if (TryMatch(notEqualRE, TokenType.NotEqualOp)) continue;
                if (TryMatch(lessThanRE, TokenType.LessThanOp)) continue;
                if (TryMatch(greaterThanRE, TokenType.GreaterThanOp)) continue;

                // Arithmetic Operators
                if (TryMatch(plusRE, TokenType.PlusOp)) continue;
                if (TryMatch(minusRE, TokenType.MinusOp)) continue;
                if (TryMatch(multiplyRE, TokenType.MultiplyOp)) continue;
                if (TryMatch(divideRE, TokenType.DivideOp)) continue;
                if (TryMatch(modRE, TokenType.ModOp)) continue;

                // Assign
                if (TryMatch(assignRE, TokenType.Assign)) continue;

                //Error (ex. 123abc,#abc ...)
                if (TryMatchError()) continue;

                // Float
                if (TryMatch(floatRE, TokenType.Float)) continue;
                
                // Integer
                if (TryMatch(integerRE, TokenType.Integer)) continue;
                
                // Identifier
                if (TryMatch(identifierRE, TokenType.Identifier)) continue;

                // Delimiters
                if (TryMatch(leftParenthesisRE, TokenType.LParenthesis)) continue;
                if (TryMatch(rightParenthesisRE, TokenType.RParenthesis)) continue;
                if (TryMatch(leftBraceRE, TokenType.LBrace)) continue;
                if (TryMatch(rightBraceRE, TokenType.RBrace)) continue;
                if (TryMatch(leftBracketRE, TokenType.LBracket)) continue;
                if (TryMatch(rightBracketRE, TokenType.RBracket)) continue;
                if (TryMatch(dotRE, TokenType.Dot)) continue;
                if (TryMatch(semicolonRE, TokenType.Semicolon)) continue;
                if (TryMatch(commaRE, TokenType.Comma)) continue;
                if (TryMatch(colonRE, TokenType.Colon)) continue;

                // Error
                Errors.Add(source[position].ToString());
                position++;

            }
        }

    }
}

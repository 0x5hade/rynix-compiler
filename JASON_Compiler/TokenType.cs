using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JASON_Compiler
{

    public enum TokenType
    {
        // Keywords
        Var, Val, Fun, Class, If, Else, While, For, In,
        Return, Null, New, Print, Input, Break, Continue, Init,

        // Data Types
        Int, FloatType, StringType, Bool, CharType, Array, Void,

        // Identifiers and Constants
        Identifier, Integer, Float, Boolean, Char, String,

        // Arithmetic Operators
        PlusOp, MinusOp, MultiplyOp, DivideOp, ModOp,

        // Boolean / Comparison Operators
        LessThanOp, GreaterThanOp, LessThanOrEqualOp,
        GreaterThanOrEqualOp, EqualOp, NotEqualOp,

        // Assignment and Range
        Assign, Range,
        
        // Delimiters
        LParenthesis, RParenthesis,
        LBrace, RBrace,
        LBracket, RBracket,
        Dot, Semicolon, Comma, Colon,

        // Comments
        SingleLineComment, MultiLineComment
    }
}

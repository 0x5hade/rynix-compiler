
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JASON_Compiler
{
    public class Node
    {
        public List<Node> Children = new List<Node>();
        
        public string Name;
        public string Lexeme;

        public Node(string N)
        {
          this.Name = N;
        }

        public Node(string N, string L)
        {
          this.Name = N;
          this.Lexeme = L;
        }
    }
    public class Parser
    {
      int InputPointer = 0;
      List<Token> TokenStream;
      public Node root;
      private TokenType? c
      {
        get
        {
          if(TokenStream == null || InputPointer >= TokenStream.Count)
            return null;
          return TokenStream[InputPointer].TokenType;
        }
      }

      public Node StartParsing(List<Token> tokenStream)
      {
        this.InputPointer = 0;
        this.TokenStream = new List<Token>();
        if (tokenStream != null)
        {
          foreach (Token token in tokenStream)
          {
            this.TokenStream.Add(token);
          }
        }

        root = new Node("Program");
        Node programNode = Program();
        if (programNode != null)
          root.Children.Add(programNode);

        if (InputPointer < this.TokenStream.Count)
        {
          Token unexpected = this.TokenStream[InputPointer];
          Errors.Error_List.Add("Parsing Error: Unexpected token '" +
              unexpected.Lexeme + "' (" + unexpected.TokenType + ").");
        }
        return root;
      }

      // Helper Functions
      bool isMem()
      {
            return c == TokenType.Fun || c == TokenType.Var || c == TokenType.Init || c == TokenType.SingleLineComment || c == TokenType.MultiLineComment;
      }
      bool isHighOp()
      {
        return c == TokenType.MultiplyOp || c == TokenType.DivideOp || c == TokenType.ModOp;
      }
      bool isLowOp()
      {
        return c == TokenType.PlusOp || c == TokenType.MinusOp;
      }
      bool isRelOp()
      {
        return c == TokenType.LessThanOp || c == TokenType.GreaterThanOp || 
          c == TokenType.LessThanOrEqualOp || c == TokenType.GreaterThanOrEqualOp || 
          c == TokenType.EqualOp || c == TokenType.NotEqualOp;
      }
      bool isExp()
      {
        return c == TokenType.LParenthesis || c == TokenType.Identifier || c == TokenType.Integer || 
          c == TokenType.Float || c == TokenType.String || c == TokenType.Boolean || c == TokenType.Null ||
          c == TokenType.New || c == TokenType.Input || c == TokenType.LBracket || c == TokenType.Char || c == TokenType.MinusOp;               
        
      }
      bool isStm()
      {
        return c == TokenType.Var || c == TokenType.Val || c == TokenType.If || c == TokenType.While || 
          c == TokenType.For || c == TokenType.Print || c == TokenType.Return || c == TokenType.Input || 
          c == TokenType.Break || c == TokenType.Continue || c == TokenType.Identifier || c == TokenType.SingleLineComment || c == TokenType.MultiLineComment;
      }

      // Comments
      
        Node Comment()
        {
            Node ret = new Node("Comment");
            if(c == TokenType.SingleLineComment) ret.Children.Add(match(TokenType.SingleLineComment));
            else ret.Children.Add(match(TokenType.MultiLineComment));
            return ret;
        }

      // Programs
      Node Program()
      {
        Node ret = new Node("Program");
        if(c == TokenType.Fun || c == TokenType.Class || isStm())
        {
          ret.Children.Add(Context());
          ret.Children.Add(Program());
          return ret;
        }
        else return null;
      }
      Node Context()
      {
        Node ret = new Node("Context");
        if(c == TokenType.Fun) ret.Children.Add(FunDec());
        else if(c == TokenType.Class) ret.Children.Add(ClassDec());
        else ret.Children.Add(Stm());
        return ret;
      }

      // Variables
      Node VarDec()
      {
        Node ret = new Node("VarDec");
        ret.Children.Add(match(TokenType.Var));
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(VarTail());
        return ret;
      }
      Node VarTail()
      {
        Node ret = new Node("VarTail");
        if(c == TokenType.Colon)
        {
          ret.Children.Add(match(TokenType.Colon));
          ret.Children.Add(Type());
          ret.Children.Add(VarValue());
        }
        else
        {
          ret.Children.Add(match(TokenType.Assign));
          ret.Children.Add(Expression());
        }
        return ret;
      }
      Node VarValue()
      {
        Node ret = new Node("VarValue");
        if(c == TokenType.Assign)
        {
          ret.Children.Add(match(TokenType.Assign));
          ret.Children.Add(Expression());
          return ret;
        }
        else return null;
      }
      Node ValDec()
      {
        Node ret = new Node("ValDec");
        ret.Children.Add(match(TokenType.Val));
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(match(TokenType.Colon));
        ret.Children.Add(Type());
        ret.Children.Add(match(TokenType.Assign));
        ret.Children.Add(Expression());
        return ret;
      }

      // Types

      Node Type()
      {
        Node ret = new Node("Type");
        if(c == TokenType.Array)
        {
          ret.Children.Add(match(TokenType.Array));
          ret.Children.Add(match(TokenType.LessThanOp));
          ret.Children.Add(Type());
          ret.Children.Add(match(TokenType.GreaterThanOp));
        }
        else ret.Children.Add(TypeWithoutArr());
        return ret;
      }
      Node TypeWithoutArr()
      {
        Node ret = new Node("TypeWithoutArr");
        if(c == TokenType.Int) ret.Children.Add(match(TokenType.Int));
        else if(c == TokenType.FloatType) ret.Children.Add(match(TokenType.FloatType));
        else if(c == TokenType.StringType) ret.Children.Add(match(TokenType.StringType));
        else if(c == TokenType.Bool) ret.Children.Add(match(TokenType.Bool));
        else if(c == TokenType.CharType) ret.Children.Add(match(TokenType.CharType));
        else ret.Children.Add(match(TokenType.Identifier));
        return ret;
      }
      Node ListOfItems()
      {
        Node ret = new Node("ListOfItems");
        ret.Children.Add(match(TokenType.LBracket));   
        ret.Children.Add(ArgList());   
        ret.Children.Add(match(TokenType.RBracket));   
        return ret;
      }

      // Expressions

      Node Expression()
      {
        Node ret = new Node("Expression");
        ret.Children.Add(ArithExp());
        ret.Children.Add(RelTail());
        return ret;
      }
      Node RelTail()
      {
        Node ret = new Node("RelTail");
        if(isRelOp())
        {
          ret.Children.Add(RelOp());
          ret.Children.Add(ArithExp());
          return ret;
        }
        else return null;
      }
      Node RelOp()
      {
        Node ret = new Node("RelOp");
        if(c == TokenType.LessThanOp) ret.Children.Add(match(TokenType.LessThanOp));
        else if(c == TokenType.GreaterThanOp) ret.Children.Add(match(TokenType.GreaterThanOp));
        else if(c == TokenType.LessThanOrEqualOp) ret.Children.Add(match(TokenType.LessThanOrEqualOp));
        else if(c == TokenType.GreaterThanOrEqualOp) ret.Children.Add(match(TokenType.GreaterThanOrEqualOp));
        else if(c == TokenType.EqualOp) ret.Children.Add(match(TokenType.EqualOp));
        else ret.Children.Add(match(TokenType.NotEqualOp));
        return ret;
      }
      Node ArithExp()
      {
        Node ret = new Node("ArithExp");
        ret.Children.Add(Term());
        ret.Children.Add(ArithExp2());
        return ret;
      }
      Node ArithExp2()
      {
        Node ret = new Node("ArithExp2");
        if(isLowOp())
        {
          ret.Children.Add(LowOp());
          ret.Children.Add(Term());
          ret.Children.Add(ArithExp2());
          return ret;
        }
        else return null;
      }
      Node LowOp()
      {
        Node ret = new Node("LowOp");
        if(c == TokenType.PlusOp) ret.Children.Add(match(TokenType.PlusOp));
        else ret.Children.Add(match(TokenType.MinusOp));
        return ret;
      }
      Node Term()
      {
        Node ret = new Node("Term");
        ret.Children.Add(Factor());
        ret.Children.Add(Term2());
        return ret;
      }
      Node Term2()
      {
        Node ret = new Node("Term2");
        if(isHighOp())
        {
          ret.Children.Add(HighOp());
          ret.Children.Add(Factor());
          ret.Children.Add(Term2());
          return ret;
        }
        else return null;
      }
      Node HighOp()
      {
        Node ret = new Node("HighOp");
        if(c == TokenType.MultiplyOp) ret.Children.Add(match(TokenType.MultiplyOp));
        else if(c == TokenType.ModOp) ret.Children.Add(match(TokenType.ModOp));
        else ret.Children.Add(match(TokenType.DivideOp));
        return ret;
      }
      Node Factor()
      {
        Node ret = new Node("Factor");
        if(c == TokenType.LParenthesis)
        {
          ret.Children.Add(match(TokenType.LParenthesis));
          ret.Children.Add(Expression());
          ret.Children.Add(match(TokenType.RParenthesis));
        }
        else if(c == TokenType.Identifier)
        {
          ret.Children.Add(match(TokenType.Identifier));
          ret.Children.Add(IdTail());
        }
        else if(c == TokenType.Integer) ret.Children.Add(match(TokenType.Integer));
        else if(c == TokenType.Float) ret.Children.Add(match(TokenType.Float));
        else if(c == TokenType.String) ret.Children.Add(match(TokenType.String));
        else if(c == TokenType.Boolean) ret.Children.Add(match(TokenType.Boolean));
        else if(c == TokenType.Null) ret.Children.Add(match(TokenType.Null));
        else if(c == TokenType.New) ret.Children.Add(CreateObject());
        else if(c == TokenType.Input) ret.Children.Add(InputStm());
        else if(c == TokenType.LBracket) ret.Children.Add(ListOfItems());
        else if (c == TokenType.MinusOp) {
          ret.Children.Add(match(TokenType.MinusOp));
          ret.Children.Add(Factor());
        }
        else ret.Children.Add(match(TokenType.Char));
        return ret;
      }
      Node IdTail()
      {
        Node ret = new Node("IdTail");
        if(c == TokenType.LParenthesis)
        {
          ret.Children.Add(match(TokenType.LParenthesis));
          ret.Children.Add(ArgList());
          ret.Children.Add(match(TokenType.RParenthesis));
          ret.Children.Add(IdTail());
          return ret;
        }
        else if(c == TokenType.Dot)
        {
          ret.Children.Add(match(TokenType.Dot));
          ret.Children.Add(match(TokenType.Identifier));
          ret.Children.Add(IdTail());
          return ret;
        }
        else if(c == TokenType.LBracket)
        {
          ret.Children.Add(match(TokenType.LBracket));
          ret.Children.Add(Expression());
          ret.Children.Add(match(TokenType.RBracket));
          ret.Children.Add(IdTail());
          return ret;
        }
        else return null;
      }

      // Functions

      Node FunDec()
      {
        Node ret = new Node("FunDec");
        ret.Children.Add(match(TokenType.Fun));
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(match(TokenType.LParenthesis));
        ret.Children.Add(ParList());
        ret.Children.Add(match(TokenType.RParenthesis));
        ret.Children.Add(match(TokenType.Colon));
        ret.Children.Add(RetType());
        ret.Children.Add(Block());
        return ret;
      }
      Node ParList()
      {
        Node ret = new Node("ParList");
        if(c == TokenType.Identifier)
        {
          ret.Children.Add(Param());
          ret.Children.Add(ParList2());
          return ret;
        }
        else return null;
      }
      Node Param()
      {
        Node ret = new Node("Param");
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(match(TokenType.Colon));
        ret.Children.Add(Type());
        return ret;
      }
      Node ParList2()
      {
        Node ret = new Node("ParList2");
        if(c == TokenType.Comma)
        {
          ret.Children.Add(match(TokenType.Comma));
          ret.Children.Add(Param());
          ret.Children.Add(ParList2());
          return ret;
        }
        else return null;
      }
      Node RetType()
      {
        Node ret = new Node("RetType");
        if(c == TokenType.Void) ret.Children.Add(match(TokenType.Void));
        else ret.Children.Add(Type());
        return ret;
      }
      Node ArgList()
      {
        Node ret = new Node("ArgList");
        if(isExp())
        {
          ret.Children.Add(Expression());
          ret.Children.Add(ArgList2());
          return ret;
        }
        else return null;
      }
      Node ArgList2()
      {
        Node ret = new Node("ArgList2");
        if(c == TokenType.Comma)
        {
          ret.Children.Add(match(TokenType.Comma));
          ret.Children.Add(Expression());
          ret.Children.Add(ArgList2());
          return ret;
        }
        else return null;
      }

      // Classes

      Node ClassDec()
      {
        Node ret = new Node("ClassDec");
        ret.Children.Add(match(TokenType.Class));
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(match(TokenType.LBrace));
        ret.Children.Add(ClassList());
        ret.Children.Add(match(TokenType.RBrace));
        return ret;
      }
      Node ClassList()
      {
        Node ret = new Node("ClassList");
        if(isMem())
        {
          ret.Children.Add(Member());
          ret.Children.Add(ClassList());
          return ret;
        }
        else return null;
      }
      Node Member()
      {
        Node ret = new Node("Member");
        if(c == TokenType.Fun) ret.Children.Add(FunDec());
        else if(c == TokenType.Var) ret.Children.Add(VarDec());
        else if(c == TokenType.SingleLineComment || c == TokenType.MultiLineComment) ret.Children.Add(Comment());
        else ret.Children.Add(ConDec());
        return ret;
      }
      Node ConDec()
      {
        Node ret = new Node("ConDec");
        ret.Children.Add(match(TokenType.Init));
        ret.Children.Add(match(TokenType.LParenthesis));
        ret.Children.Add(ParList());
        ret.Children.Add(match(TokenType.RParenthesis));
        ret.Children.Add(Block());
        return ret;
      }
      Node CreateObject()
      {
        Node ret = new Node("CreateObject");
        ret.Children.Add(match(TokenType.New));
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(match(TokenType.LParenthesis));
        ret.Children.Add(ArgList());
        ret.Children.Add(match(TokenType.RParenthesis));
        return ret;
      }

      // Statements

      Node Block()
      {
        Node ret = new Node("Block");
        ret.Children.Add(match(TokenType.LBrace));
        ret.Children.Add(Stms());
        ret.Children.Add(match(TokenType.RBrace));
        return ret;
      }
      Node Stms()
      {
        Node ret = new Node("Stms");
        if(isStm())
        {
          ret.Children.Add(Stm());
          ret.Children.Add(Stms());
          return ret;
        }
        else return null;
      }
      Node Stm()
      {
        Node ret = new Node("Stm");
        if(c == TokenType.Var) ret.Children.Add(VarDec());
        else if(c == TokenType.Val) ret.Children.Add(ValDec());
        else if(c == TokenType.If) ret.Children.Add(IfStm());
        else if(c == TokenType.While) ret.Children.Add(WhileStm());
        else if(c == TokenType.For) ret.Children.Add(ForStm());
        else if(c == TokenType.Print) ret.Children.Add(PrintStm());
        else if(c == TokenType.Return) ret.Children.Add(RetStm());
        else if(c == TokenType.Input) ret.Children.Add(InputStm());
        else if(c == TokenType.Break) ret.Children.Add(match(TokenType.Break));
        else if(c == TokenType.Continue) ret.Children.Add(match(TokenType.Continue));
        else if(c == TokenType.SingleLineComment || c == TokenType.MultiLineComment) ret.Children.Add(Comment());
        else ret.Children.Add(IdStm());
        return ret;
      }
      Node IdStm()
      {
        Node ret = new Node("IdStm");
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(NameTail());
        return ret;
      }
      Node NameTail()
      {
        Node ret = new Node("NameTail");
        if(c == TokenType.Assign)
        {
          ret.Children.Add(match(TokenType.Assign));
          ret.Children.Add(Expression());
          return ret;
        }
        else if(c == TokenType.LParenthesis)
        {
          ret.Children.Add(match(TokenType.LParenthesis));
          ret.Children.Add(ArgList());
          ret.Children.Add(match(TokenType.RParenthesis));
          ret.Children.Add(CallTail());
          return ret;
        }
        else if(c == TokenType.Dot)
        {
          ret.Children.Add(match(TokenType.Dot));
          ret.Children.Add(match(TokenType.Identifier));
          ret.Children.Add(NameTail());
          return ret;
        }
        else if(c == TokenType.LBracket)
        {
          ret.Children.Add(match(TokenType.LBracket));
          ret.Children.Add(Expression());
          ret.Children.Add(match(TokenType.RBracket));
          ret.Children.Add(IndexTail());
          return ret;
        }
        else return null;
      }
      Node IndexTail()
      {
        Node ret = new Node("IndexTail");
        if(c == TokenType.Assign)
        {
          ret.Children.Add(match(TokenType.Assign));
          ret.Children.Add(Expression());
        }
        else if(c == TokenType.Dot)
        {
          ret.Children.Add(match(TokenType.Dot));
          ret.Children.Add(match(TokenType.Identifier));
          ret.Children.Add(NameTail());
        }
        else if(c == TokenType.LBracket)
        {
          ret.Children.Add(match(TokenType.LBracket));
          ret.Children.Add(Expression());
          ret.Children.Add(match(TokenType.RBracket));
          ret.Children.Add(IndexTail());
        }
        return ret;
      }
      Node CallTail()
      {
        Node ret = new Node("CallTail");
        if(c == TokenType.Dot)
        {
          ret.Children.Add(match(TokenType.Dot));
          ret.Children.Add(match(TokenType.Identifier));
          ret.Children.Add(NameTail());
          return ret;
        }
        else if(c == TokenType.LBracket)
        {
          ret.Children.Add(match(TokenType.LBracket));
          ret.Children.Add(Expression());
          ret.Children.Add(match(TokenType.RBracket));
          ret.Children.Add(IndexTail());
          return ret;
        }
        else return null;
      }
      Node IfStm()
      {
        Node ret = new Node("IfStm");
        ret.Children.Add(match(TokenType.If));
        ret.Children.Add(Expression());
        ret.Children.Add(Block());
        ret.Children.Add(ElseStm());
        return ret;
      }
      Node ElseStm()
      {
        Node ret = new Node("ElseStm");
        if(c == TokenType.Else)
        {
          ret.Children.Add(match(TokenType.Else));
          ret.Children.Add(Block());
          return ret;
        }
        else return null;
      }
      Node WhileStm()
      {
        Node ret = new Node("WhileStm");
        ret.Children.Add(match(TokenType.While));
        ret.Children.Add(Expression());
        ret.Children.Add(Block());
        return ret;
      }
      Node ForStm()
      {
        Node ret = new Node("ForStm");
        ret.Children.Add(match(TokenType.For));
        ret.Children.Add(match(TokenType.Identifier));
        ret.Children.Add(match(TokenType.In));
        ret.Children.Add(Expression());
        ret.Children.Add(Distin());
        ret.Children.Add(Block());
        return ret;
      }
      Node Distin()
      {
        Node ret = new Node("Distin");
        if(c == TokenType.Range)
        {
          ret.Children.Add(match(TokenType.Range));
          ret.Children.Add(Expression());
          return ret;
        }
        else return null;
      }
      Node PrintStm()
      {
        Node ret = new Node("PrintStm");
        ret.Children.Add(match(TokenType.Print));
        ret.Children.Add(match(TokenType.LParenthesis));
        ret.Children.Add(Expression());
        ret.Children.Add(match(TokenType.RParenthesis));
        return ret;
      }
      Node RetStm()
      {
        Node ret = new Node("RetStm");
        if(c == TokenType.Return)
        {
          ret.Children.Add(match(TokenType.Return));
          ret.Children.Add(Expression());
          return ret;
        }
        else return null;
      }
      Node InputStm()
      {
        Node ret = new Node("InputStm");
        ret.Children.Add(match(TokenType.Input));
        ret.Children.Add(match(TokenType.LParenthesis));
        ret.Children.Add(match(TokenType.RParenthesis));
        return ret;
      }

      public Node match(TokenType ExpectedToken)
      {

        if (InputPointer < TokenStream.Count)
        {
      if (ExpectedToken == TokenStream[InputPointer].TokenType)
      {
        String lexeme = TokenStream[InputPointer].Lexeme;            // add back
        InputPointer++;
        Node newNode = new Node(ExpectedToken.ToString(), lexeme);   // add lexeme back
        return newNode;
      }
          else
          {
            Errors.Error_List.Add("Parsing Error: Expected "
                + ExpectedToken.ToString() + " and " +
                TokenStream[InputPointer].TokenType.ToString() +
                "  found\r\n");
            InputPointer++;
            return null;
          }
        }
        else
        {
          Errors.Error_List.Add("Parsing Error: Expected "
              + ExpectedToken.ToString()  + "\r\n");
          InputPointer++;
          return null;
        }
      }
      public static TreeNode PrintParseTree(Node root)
      {
        TreeNode tree = new TreeNode("Parse Tree");
        TreeNode treeRoot = PrintTree(root);
        if (treeRoot != null)
          tree.Nodes.Add(treeRoot);
        return tree;
      }
      static TreeNode PrintTree(Node root)
      {
        if (root == null || root.Name == null)
          return null;
        TreeNode tree = new TreeNode(root.Name);
        if (root.Children.Count == 0)
          return tree;
        foreach (Node child in root.Children)
        {
          if (child == null)
            continue;
          tree.Nodes.Add(PrintTree(child));
        }
        return tree;
      }
    }
}

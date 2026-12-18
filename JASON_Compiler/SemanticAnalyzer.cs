using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JASON_Compiler
{
  // You can change this part for Rynix
  public class Symbol
  {
    public string Name;
    public string Type; 
    public string Kind;
    public string Scope;
    public List<Symbol> FunParams = new List<Symbol>();

    public Symbol(string name, string type, string kind, string scope) // You can change this part for Rynix
    {
      Name = name;
      Type = type;
      Kind = kind;
      Scope = scope;
    }

    public Symbol(string name, string type, string kind, string scope, List<Symbol> funParams) 
    {
      Name = name;
      Type = type;
      Kind = kind;
      Scope = scope;
      FunParams = funParams;
    }

  }
  public class SymbolTable // You can change this part for Rynix (e.g. check scope)
  {
    public List<Symbol> Symbols = new List<Symbol>();

    public bool LookupCurrent(string name, string CurrentScope)
    {   // check whether the table has the given name (variable or procedure)
      return Symbols.Any(s => s.Name == name && s.Scope == CurrentScope);
    }

    public void Add(Symbol symbol)
    {   // add new symbol (variable or procedure)
      Symbols.Add(symbol);
    }

    public Symbol Lookup(string name, Stack<string> scopeStack)
    {   // return the first element with this value or default element
      Symbol found = null;
      foreach (string scope in scopeStack) 
      {
        found = Symbols.FirstOrDefault(s => s.Name == name && s.Scope == scope);
        if (found == null) {
          return null;
        }
      }
      return found;
    }

    public Symbol LookupScope(string name, string scope) {
        Symbol s = Symbols.FirstOrDefault(x => x.Name == name && x.Scope == scope);
        if (s != null)
          return s;
    }
  }

  public class SemanticAnalyzer
  {
    public SymbolTable symbolTable = new SymbolTable();
    public Stack<string> CurrentScope = new Stack<string>(); // keep up with your scope (global, specific function, class name, etc...)
    public void StartSemanticAnalysis(Node root) 
    {
      // write you code here.
      CurrentScope.Clear();
      CurrentScope.Push("Global"); 
      symbolTable = new SymbolTable();
      Analyze(root);
    }

    List<string> nodeWithChildren = new List<string> {
      "Program", "Context", "Stms", "Stm", "ClassList", "Member", "ParList", "ParList2", "Block"
    };

    List<string> nodeDec = new List<string> {
      "FunDec", "ClassDec", "VarDec", "ValDec", "ConDec"
    };

    List<string> nodeStm = new List<string> {
      "IfStm", "ForStm", "WhileStm", "ElseStm", "IdStm", "RetStm", "PrintStm", "InputStm"
    };

    List<string> nodeType = new List<string> {
      "Type", "TypeWithoutArr", "RetType"
    };

    List<string> nodeExpr = new List<string> {
      "Expression", "RelTail", "RelOp", "ArithExp", "ArithExp2", "LowOp", "Term", "Term2", "HighOp", "Factor", 
      "ArgList", "ArgList2", "VarValue", "Distin"
    }; 

    List<string> nodeOther = new List<string> {

    };

    // Valid Datatypes in Rynix
    List<string> validDataTypes = new List<string> {
      "Int", "FloatType", "StringType", "Bool", "CharType"
    };

    string GetType(Node node) {
      if (node == null) {
        return null;
      }

      List<Node> children = node.Children;

      // Type
      if (node.Name == "Type") {
        Node type = children[0];
        // if type is array
        if (type.Name == "Array") {
          type = children[2];
          return "Array<" + GetType(type) + ">";
        } else {
          // if type without array
          return GetType(type);
        }
      }
      // Type without Array 
      else if (node.Name == "TypeWithoutArr") {
        Node type = children[0];

        if (validDataTypes.Contains(type.Name)) {
          return type.Lexeme; 
        } else {
          Symbol retClass = symbolTable.Lookup(type.Lexeme, CurrentScope);
          if (retClass == null || retClass.Kind != "ClassDec") {
            Errors.Error_List.Add("Error: undefined type '" + type.Lexeme + "'");
            return null;
          }
          return type.Lexeme;
        }

      }
      // return type
      else if (node.Name == "RetType") {
        Node type = children[0];

        if (type.Name == "Void") {
          return type.Name;
        } else {
          string t = GetType(type);
          return t;
        }
      }

      // if not valid type
      return null;
    }

    string ArithExpTypeCheck(string a, string b) {
      if (a == "Int" && b == "Int") {
        return "Int";
      }
      else if ((a == "Int" || a == "Float") && (b == "Float" || b == "Int")) {
        return "Float";
      }

      Errors.Error_List.Add("Error: Types '" + a + "' and '" + b + "' do not match.");
      return null;
    }

    string RelExpTypeCheck(string a, string op, string b) {
      bool aIsNum = false;
      bool bIsNum = false;

      if ((a == "Int" || a == "Float")) {
        aIsNum = true;
      }

      if ((b == "Int" || b == "Float")) {
        bIsNum = true;
      }

      if (op == "EqualOp" || op == "NotEqualOp") {
        if (a == b || (aIsNum == true && bIsNum == true) || a == "Null" || b == "Null") {
          return "Bool";
        }
      } else {
        if ((aIsNum == true && bIsNum == true)) {
          return "Bool";
        }
      }

      Errors.Error_List.Add("Error: Types '" + a + "' and '" + b + "' do not match.");
      return null;

    }

    void GetArgTypes(Node node, List<string> types) {
      if (node == null) {
        return;
      }

      List<Node> children = node.Children;

      if (node.Name == "ArgList") {
        types.Add(HandleExpr(node.Children[0]));
        GetArgTypes(node.Children[1], types);
      }
      else if (node.Name == "ArgList2") {
        types.Add(HandleExpr(node.Children[1]));
        GetArgTypes(node.Children[2], types);
      }

      return;
    }

    string HandleFactor(Node node) {
      List<Node> children = node.Children;
      Node n = children[0];

      if (n.Name == "LParenthesis") {
        return HandleExpr(children[1]);
      }
      else if (n.Name == "Integer") {
        return "Int";
      }
      else if (n.Name == "Float") {
        return "Float";
      }
      else if (n.Name == "String") {
        return "String";
      }
      else if (n.Name == "Boolean") {
        return "Bool";
      }
      else if (n.Name == "Char") {
        return "Char";
      }
      else if (n.Name == "Null") {
        return "Null";
      }
      else if (n.Name == "Identifier")
      {
        Symbol s = CheckDeclared(n);
        if (s == null) return null;

        Node tail = children[1];
        if (tail != null && tail.Children[0].Name == "LParenthesis" && s.Kind != "FunDec")
          Errors.Error_List.Add("Error: " + n.Lexeme + " is not a function!");

        return s.Type;
      }
      else if (n.Name == "InputStm") {
        return "String";
      } 
      else if (n.Name == "ListOfItems") {
        List<string> types = new List<string>();
        GetArgTypes(n.Children[1], types);

        if (types.Count == 0) {
          Errors.Error_List.Add("Error: Must specify an array type!");
          return null;
        }

        string first = types.FirstOrDefault(t => t != null);
        bool match = true;
        foreach (string type in types) {
          if (type != null && first != type) {
            Errors.Error_List.Add("Error: Types '" + first + "' and '" + type + "' do not match.");
            match = false;
            break;
          }
        }

        if (!match) {
          return null;
        }

        if (first == null) {
          return null;
        }

        return "Array<" + first + ">";
      }
      else if (n.Name == "CreateObject") {
        string className = n.Children[1].Lexeme;

        List<string> types = new List<string>();
        GetArgTypes(n.Children[3], types);

        Symbol c = symbolTable.Lookup(className, CurrentScope);
        if (c== null || c.Kind != "ClassDec") {
          Errors.Error_List.Add("Error: class is undefined, '" + className);
          return null;
        }

        bool exists = symbolTable.LookupScope("init", className);

        if (exists) {

        }

      }

      return null;
    }

    string HandleExpr(Node node) {
      if (node == null) {
        return null;
      }
      List<Node> children = node.Children;
      // Expression
      // if factor ()
      if (node.Name == "Factor") {
        return HandleFactor(node);
      }

      // if term or arithexp (*, %, /, +, -)
      else if (node.Name == "Term" || node.Name == "ArithExp") {
        string a = HandleExpr(children[0]);
        if (children[1] == null) {
          return a;
        }
        string b = HandleExpr(children[1]);

        string ret = ArithExpTypeCheck(a, b);
        return ret;
      }
      else if (node.Name == "Term2" || node.Name == "ArithExp2") {
        string a = HandleExpr(children[1]);
        if (children[2] == null) {
          return a;
        }
        string b = HandleExpr(children[2]);

        string ret = ArithExpTypeCheck(a, b);
        return ret;
      }
      // finally, if it's a relation lol (>, <...etc)
      else if (node.Name == "Expression") {
        string a = HandleExpr(children[0]);
        if (children[1] == null) {
          return a;
        }

        Node relTail = children[1];
        string op = relTail.Children[0].Children[0].Name;
        string b = HandleExpr(relTail.Children[1]);

        string ret = RelExpTypeCheck(a, op, b);

        return ret;
      }


      return null;
    }

    // while condition {block}
    // if condition {block}
    //
    int cnt = 0;
    void HandleStm(Node node) {
      if (node == null) {
        return;
      }

      List<Node> children = node.Children;

      // If conditions
      if (node.Name == "IfStm") {
        string condition = HandleExpr(children[1]);

        if (condition != "Bool" && condition != null) {
          Errors.Error_List.Add("Error: if condition must be a boolean.");
        }

        CurrentScope.Push("If_" + (++cnt));
        Analyze(children[2]);
        CurrentScope.Pop();

        if (children[3] != null) {
          HandleStm(children[3]);
        }

      // Else conditions
      } else if (node.Name == "ElseStm") {
        CurrentScope.Push("Else_" + (++cnt));
        Analyze(children[1]);
        CurrentScope.Pop();

      // While conditions
      } else if (node.Name == "WhileStm") {
        string condition = HandleExpr(children[1]);

        if (condition != "Bool" && condition != null) {
          Errors.Error_List.Add("Error: while condition must be a boolean.");
        }

        CurrentScope.Push("While_" + (++cnt));
        Analyze(children[2]);
        CurrentScope.Pop();
      } else if (node.Name == "IdStm") 
      {
        // To be implemented next. #3 in the list lol.
        Symbol s = CheckDeclared(children[0]);
        if (s == null) return;

        Node tail = children[1];
        if (tail != null && tail.Children[0].Name == "LParenthesis" && s.Kind != "FunDec")
          Errors.Error_List.Add("Error: " + children[0].Lexeme + " is not a function!");
      }
      // Handle Printing
      else if (node.Name == "PrintStm") {
        string x = HandleExpr(children[2]);

        if (x == "Void" || x == "Null") {
          Errors.Error_List.Add("Error: Can't print a " + x + " function!");
        }
      } else if (node.Name == "InputStm") {
        // Not sure what to do here.
      } else if (node.Name == "ForStm") {
        // for item in items {block}
        string type = null;

        if (children[4] == null) {
          string arr = HandleExpr(children[3]);
          if (arr.StartsWith("Arr")) {
            type = arr.Remove(0, 6);
            type = type.Remove(arr.Length - 1);
          } else {
            Errors.Error_List.Add("Error: Can't use a non-array type in for loop.");
          }
        }
        // for i in expr [distin -> (.. expr)] {block}
        else {
          string start = children[3];
          string end = children[4].Children[3];

          if (start == "Int" && end == "Int") {            
            type = "Int";
          } else {
            Errors.Error_list.Add("Error: Range variables must be Int.")
          }
        }

        string iVar = children[1].Lexeme;
        string scope = "FOr_" + (++cnt);

        if (type != null) {
          Symbol s = new Symbol(iVar, type, "VarDec", scope)
          symbolTable.Add(s);
        }

        CurrentScope.Push(scope);
        Analyze(children[5]);
        CurrentScope.Pop();
      }
    }

    //task 1
    //duplicate variables, classes, objects and functions
    //+ duplicate constants

    // To-Do: Handle Function block (not done) & Class block (done)
    void HandleDuplicate (Node node)
    {
      if (node == null) 
        return;

      List<Node> children = node.Children;
      bool exists;

      // check if the node is a variable OR object
      if (node.Name == "VarDec") 
      {    
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return;
        }

        else if (!exists) 
        {
          Node tail = children[2];
          string type;
          if (tail.Children[0] != null && tail.Children[0].Name == "Colon") 
            type = GetType(tail.Children[1]);
          else
            type = HandleExpr(tail.Children[1]);    
          //not too sure about node.Name for the kind of symbol, but I think it should be fine
          symbolTable.Add(new Symbol(children[1].Lexeme, type, node.Name, CurrentScope.Peek()));
          return;
        }
      }
      //check if the node is a constant
      else if (node.Name == "ValDec")
      {
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return;
        }

        else if (!exists) 
        {
          symbolTable.Add(new Symbol(children[1].Lexeme, GetType(children[3]), node.Name, CurrentScope.Peek()));
          return;
        }
      }
      //check if the node is a function
      else if (node.Name == "FunDec")
      {
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return;
        }

        else if (!exists) 
        {
          //what is the type of function? I think it should be the return type
          symbolTable.Add(new Symbol(children[1].Lexeme, GetType(children[6]), node.Name, CurrentScope.Peek()));
          return;
        }
      }
      //check if the node is a class
      else if (node.Name == "ClassDec")
      {
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return;
        }

        else if (!exists) 
        {
          symbolTable.Add(new Symbol(children[1].Lexeme, children[1].Lexeme, node.Name, CurrentScope.Peek()));

          // To handle what's inside of a class block
          CurrentScope.Push(children[1].Lexeme);
          Analyze(children[3]);
          CurrentScope.Pop();
          return;
        }
      }
    }
    //task 2
    // check if the node is a variable, Constant, Function, Class or Object and is not declared before
    //---------------helper functions----------------
    Symbol CheckDeclared (Node node)
    {
      if (node == null) return null;

      Symbol s = symbolTable.Lookup(node.Lexeme, CurrentScope);
      if (s == null)
      {
        Errors.Error_List.Add("Error: Identifier '" + node.Lexeme + "' is not declared!");
        return null;
      }
      else
        return s;
    }
    void HandleFnBody(Node node)
    {
      List<Node> children = node.Children;
      CurrentScope.Push("Function_" + children[1].Lexeme);
      AddParamas(children[3]);
      Analyze(children[7]);
      CurrentScope.Pop();
    }
    void HandleClassBody(Node node)
    {
      CurrentScope.Push("Class_" + node.Children[1].Lexeme);
      Analyze(node.Children[3]);
      CurrentScope.Pop();
    }
    void HandleConstructor(Node node)
    {
      CurrentScope.Push("Constructor_" + CurrentScope.Peek());
      AddParamas(node.Children[2]);
      Analyze(node.Children[4]);
      CurrentScope.Pop();
    }


      void AddParamas(Node node)
      {
        if (node == null) return;
        Node currParam = (node.Name == "ParList") ? node.Children[0] : node.Children[1];
        Node nextParam  = (node.Name == "ParList") ? node.Children[1] : node.Children[2];

        string name = currParam.Children[0].Lexeme;
        if (symbolTable.LookupCurrent(name, CurrentScope.Peek()))
          Errors.Error_List.Add("Error: Identifier '" + name + "' already exists!");
        else
          symbolTable.Add(new Symbol(name, GetType(currParam.Children[2]), "Param", CurrentScope.Peek()));

        AddParamas(nextParam);
      }
    void HandleInputOutput(Node node) {

    }

    void HandleOther(Node node) {

    }

    void Analyze(Node node)
    {
      // write your code here and add any additional functions you need
      if (node == null) {
        return;
      }

      // Node has children
      if (nodeWithChildren.Contains(node.Name)){
        List<Node> children = node.Children;

        foreach (Node child in children) { 
          Analyze(child);
        }
      } else {
        // Handle Expression (post-order traversal) 
        if (nodeExpr.Contains(node.Name)) {
          string ret = HandleExpr(node);

          if (ret == null) {
            return;
          }
        }
        // Handle Dec
        else if (nodeDec.Contains(node.Name))
        {
          HandleDuplicate(node); 
          if (node.Name == "FunDec")
            HandleFnBody(node);
          else if (node.Name == "ClassDec")
            HandleClassBody(node);
          else if (node.Name == "ConDec")
            HandleConstructor(node);
        }

        // Handle Statemnet
        else if (nodeStm.Contains(node.Name)) {
          HandleStm(node);
        }

        // Handle Assignment 

        // Handle Type

        // Handle Other
      }
    }
  }

}

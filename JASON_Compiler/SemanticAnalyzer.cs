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
        if (found != null) {
          return found;
        }
      }
      return null;
    }

    public Symbol LookupScope(string name, string scope) {
        Symbol s = Symbols.FirstOrDefault(x => x.Name == name && x.Scope == scope);
        if (s != null)
          return s;
        return null;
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
      "IfStm", "ForStm", "WhileStm", "ElseStm", "IdStm", "RetStm", "PrintStm", "InputStm", "Break", "Continue"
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
      if (a == null || b == null) {
        return null;
      }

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
      if (a == null || b == null) {
        return null;
      }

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
      else if (n.Name == "MinusOp") {
        string t = HandleFactor(children[1]);

        if (t != "Int" && t != "Float") {
          Errors.Error_List.Add("Error: can not negate non-int/non-float variables.");
          return null;
        }
        return t;
      }
      else if (n.Name == "Identifier")
      {
        Symbol s = CheckDeclared(n);
        if (s == null) return null;

        string type = s.Type;
        string name = n.Lexeme;
        Node tail = children[1];

        while (tail != null) {

          string curr = tail.Children[0].Name;

          // If function call -> test()
          if (curr == "LParenthesis") {
            if (s == null || s.Kind != "FunDec") {
              Errors.Error_List.Add("Error: " + name + " is not a function.");
              return null;
            }

            CheckArgs(s.FunParams, name, tail.Children[1]);
  
            s = null;
            tail = tail.Children[3];
          }
          // if array -> arr[i]
          else if (curr == "LBracket") {
            if (type == null) return null;

            if (!type.StartsWith("Array<") || !type.EndsWith(">")) {
              Errors.Error_List.Add("Error: " + name + " must be an array.");
              return null;
            }

            string i = HandleExpr(tail.Children[1]);
            if (i != "Int" && i != null) {
              Errors.Error_List.Add("Error: Array index must be an Int.");
            }

            type = type.Remove(0, 6);
            type = type.Remove(type.Length - 1);
            s = null;
            tail = tail.Children[3]; // advance iterator lol
          }
          // if access vars inside -> n.Name
          else if (curr == "Dot") {
            if (type == null) return null;

            // 1. if array.length
            string v = tail.Children[1].Lexeme;
            if (type.StartsWith("Array") && v == "length") {
              type = "Int";
              s = null;
              name = v;
              tail = tail.Children[2];
              continue;
            }

            // 2. if class.sth
            Symbol c = symbolTable.Lookup(type, CurrentScope);

            if (c == null || c.Kind != "ClassDec") {
              Errors.Error_List.Add("Error: " + type + " is not a class.");
              return null;
            }
            Symbol m = symbolTable.LookupScope(v, "Class_" + type);
            if (m == null) {
              Errors.Error_List.Add("Error: " + v + " is not in class " + type);
              return null;
            }

            s = m;
            type = m.Type;
            name = v;
            tail = tail.Children[2];
          }
        }
        if (s != null && (s.Kind == "ClassDec" || s.Kind == "FunDec"))
        {
          string err = (s.Kind == "ClassDec") ? "class" : "function";
          Errors.Error_List.Add("Error: '" + name + "' is a " + err + " not a value.");
          return null;
        }
        return type;
      }
      else if (n.Name == "InputStm") {
        return "String";
      } 
      else if (n.Name == "ListOfItems") {
        List<string> types = new List<string>();
        GetArgTypes(n.Children[1], types);

        if (types.Count == 0 && n.Children[1] != 0) {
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

        Symbol c = symbolTable.Lookup(className, CurrentScope);
        if (c== null || c.Kind != "ClassDec") {
          Errors.Error_List.Add("Error: class is undefined, " + className);
          return null;
        }

        Symbol s = symbolTable.LookupScope("init", "Class_" + className);

        if (s != null) {
          CheckArgs(s.FunParams, className, n.Children[3]);
        } else {
          List<Symbol> p = new List<Symbol>();
          CheckArgs(p, className, n.Children[3]);
        }

        return className;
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
    int cnt2 = 0;
    string currentFunRetType = null;
    bool inFunction = false;
    bool hasReturn = false;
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
        cnt2++;
        Analyze(children[2]);
        CurrentScope.Pop();
        cnt2--;
      } else if (node.Name == "IdStm") 
      {
        Symbol currSymbol = CheckDeclared(children[0]);
        if (currSymbol == null) return;

        string type = currSymbol.Type;
        string name = children[0].Lexeme;
        Node tail = children[1];

        while (tail != null && tail.Children.Count > 0) {
          string curr = tail.Children[0].Name;

          // Function / method call -> greet("Ahmed") or s1.display()
          if (curr == "LParenthesis") {
            if (currSymbol == null || currSymbol.Kind != "FunDec") {
              Errors.Error_List.Add("Error: " + name + " is not a function!");
              return;
            }

            CheckArgs(currSymbol.FunParams, name, tail.Children[1]);

            currSymbol = null;
            tail = tail.Children[3]; // CallTail
          }
          // Array index -> numbers[0] = 100 or students[0].display()
          else if (curr == "LBracket") {
            if (type == null) return;

            if (!type.StartsWith("Array<") || !type.EndsWith(">")) {
              Errors.Error_List.Add("Error: " + name + " must be an array.");
              return;
            }

            string i = HandleExpr(tail.Children[1]);
            if (i != "Int" && i != null) {
              Errors.Error_List.Add("Error: Array index must be an Int.");
            }

            type = type.Remove(0, 6);
            type = type.Remove(type.Length - 1);
            currSymbol = null;
            tail = tail.Children[3]; // IndexTail
          }
          // Member access -> student.name = "Ali" or s1.display()
          else if (curr == "Dot") {
            if (type == null) return;

            string wantToFindName = tail.Children[1].Lexeme;
            if (type.StartsWith("Array<") && wantToFindName == "length") {
              type = "Int";
              currSymbol = null;
              name = wantToFindName;
              tail = tail.Children[2];
              continue;
            }

            Symbol classSymbol = symbolTable.Lookup(type, CurrentScope);
            if (classSymbol == null || classSymbol.Kind != "ClassDec") {
              Errors.Error_List.Add("Error: " + type + " is not a class.");
              return;
            }

            Symbol memberSymbol = symbolTable.LookupScope(wantToFindName, "Class_" + type);
            if (memberSymbol == null) {
              Errors.Error_List.Add("Error: " + wantToFindName + " is not in class " + type);
              return;
            }

            currSymbol = memberSymbol;
            type = memberSymbol.Type;
            name = wantToFindName;
            tail = tail.Children[2]; // NameTail
          }
          // Assignment -> x = expr, numbers[0] = expr, student.name = expr
          else if (curr == "Assign") {
            if (currSymbol != null && currSymbol.Kind == "ValDec") {
              Errors.Error_List.Add("Error: Cannot reassign constant '" + name + "'.");
              return;
            }
            if (currSymbol != null && (currSymbol.Kind == "FunDec" || currSymbol.Kind == "ClassDec")) {
              Errors.Error_List.Add("Error: Cannot assign to '" + name + "'.");
              return;
            }

            CheckAssign(name, type, tail.Children[1]);
            break;
          }
        }
      }
      // Handle Printing
      else if (node.Name == "PrintStm") {
        string x = HandleExpr(children[2]);

        if (x == "Void" || x == "Null") {
          Errors.Error_List.Add("Error: Can't print a " + x + " function!");
        }
      } else if (node.Name == "InputStm") {
        // Not sure what to do here.
      } else if (node.Name == "RetStm") {
        string retType = HandleExpr(children[1]);

        if (!inFunction) {
          Errors.Error_List.Add("Error: 'return' statement cannot be used outside a function.");
          return;
        }

        hasReturn = true;

        if (currentFunRetType == "Void") {
          Errors.Error_List.Add("Error: Void function cannot return a value.");
          return;
        }

        if (currentFunRetType != null && retType != null && !CanAssign(currentFunRetType, retType)) {
          Errors.Error_List.Add("Error: Cannot return '" + retType + "' from function expecting '" + currentFunRetType + "'.");
        }
      } else if (node.Name == "ForStm") {
        // for item in items {block}
        string type = null;

        if (children[4] == null) {
          string arr = HandleExpr(children[3]);

          if (arr != null && arr.StartsWith("Array")) {
            type = arr.Remove(0, 6);
            type = type.Remove(type.Length - 1);
          } else {
            Errors.Error_List.Add("Error: Can't use a non-array type in for loop.");
          }
        }
        // for i in expr [distin -> (.. expr)] {block}
        else {
          string start = HandleExpr(children[3]); // expr
          string end = HandleExpr(children[4].Children[1]); // expr

          if (start == "Int" && end == "Int") {            
            type = "Int";
          } else {
            Errors.Error_List.Add("Error: Range variables must be Int.");
          }
        }

        string iVar = children[1].Lexeme;
        string scope = "FOr_" + (++cnt);

        if (type != null) {
          Symbol currSymbol = new Symbol(iVar, type, "VarDec", scope);
          symbolTable.Add(currSymbol);
        }

        cnt2++;
        CurrentScope.Push(scope);
        Analyze(children[5]);
        CurrentScope.Pop();
        cnt2--;
      } else if (node.Name == "Continue" || node.Name == "Break") {
        if (cnt2 == 0) {
          Errors.Error_List.Add("Error: can not have continue or break outside of loop body.");
          return;
        }
      }
    }

    //task 1
    //duplicate variables, classes, objects and functions
    //+ duplicate constants

    // To-Do: Handle Function block (not done) & Class block (done)
    bool HandleDuplicate (Node node)
    {
      if (node == null) 
        return false;

      List<Node> children = node.Children;
      bool exists;

      // check if the node is a variable OR object
      if (node.Name == "VarDec") 
      {    
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return false;
        }

        else if (!exists) 
        {
          Node tail = children[2];
          string type;

          if (tail.Children[0] != null && tail.Children[0].Name == "Colon") {
            type = GetType(tail.Children[1]);
            if (tail.Children[2] != null) {
              CheckAssign(children[1].Lexeme, type, tail.Children[2].Children[1]);
            }
          }
          else {
            type = HandleExpr(tail.Children[1]);   

            if (type == "Void" || type == "Null") {
              Errors.Error_List.Add("Error: Can not assign type null or void to variable.);
            }
          }


          //not too sure about node.Name for the kind of symbol, but I think it should be fine
          symbolTable.Add(new Symbol(children[1].Lexeme, type, node.Name, CurrentScope.Peek()));
          return true;
        }
      }
      //check if the node is a constant
      else if (node.Name == "ValDec")
      {
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return false;
        }

        else if (!exists) 
        {
          string type = GetType(children[3]);
          CheckAssign(children[1].Lexeme, type, children[5]);
          symbolTable.Add(new Symbol(children[1].Lexeme, type, node.Name, CurrentScope.Peek()));
          return true;
        }
      }
      //check if the node is a function
      else if (node.Name == "FunDec")
      {
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return false;
        }

        else if (!exists) 
        {
          //what is the type of function? I think it should be the return type
          symbolTable.Add(new Symbol(children[1].Lexeme, GetType(children[6]), node.Name, CurrentScope.Peek()));
          return true;
        }
      }
      //check if the node is a class
      else if (node.Name == "ClassDec")
      {
        exists = symbolTable.LookupCurrent(children[1].Lexeme, CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Identifier '" + children[1].Lexeme + "' already exists!");
          return false;
        }

        else if (!exists) 
        {
          symbolTable.Add(new Symbol(children[1].Lexeme, children[1].Lexeme, node.Name, CurrentScope.Peek()));
          return true;
        }
      }
      else if (node.Name == "ConDec")
      {
        exists = symbolTable.LookupCurrent("init", CurrentScope.Peek());

        if (exists) 
        {
          Errors.Error_List.Add("Error: Constructor already exists!");
          return false;
        }

        else if (!exists) 
        {
          symbolTable.Add(new Symbol("init", CurrentScope.Peek(), node.Name, CurrentScope.Peek()));
          return true;
        }
      }
      return false;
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
      Symbol s = symbolTable.LookupScope(children[1].Lexeme, CurrentScope.Peek());
      string prevRet = currentFunRetType;
      bool prevInFun = inFunction;
      bool prevHasRet = hasReturn;

      currentFunRetType = s.Type;
      inFunction = true;
      hasReturn = false;

      CurrentScope.Push("Function_" + CurrentScope.Peek() + "_" + children[1].Lexeme);
      AddParamas(children[3], s.FunParams);
      Analyze(children[7]);
      CurrentScope.Pop();

      if (s.Type != null && s.Type != "Void" && !hasReturn) {
        Errors.Error_List.Add("Error: Function '" + children[1].Lexeme + "' must return a value of type '" + s.Type + "'.");
      }

      currentFunRetType = prevRet;
      inFunction = prevInFun;
      hasReturn = prevHasRet;
    }

    void HandleClassBody(Node node)
    {
      CurrentScope.Push("Class_" + node.Children[1].Lexeme);
      Analyze(node.Children[3]);
      CurrentScope.Pop();
    }

    void HandleConstructor(Node node)
    {
      Symbol s = symbolTable.LookupScope("init", CurrentScope.Peek());
      string prevRet = currentFunRetType;
      bool prevInFun = inFunction;
      bool prevHasRet = hasReturn;

      currentFunRetType = "Void";
      inFunction = true;
      hasReturn = false;

      CurrentScope.Push("Constructor_" + CurrentScope.Peek());
      AddParamas(node.Children[2], s.FunParams);
      Analyze(node.Children[4]);
      CurrentScope.Pop();

      currentFunRetType = prevRet;
      inFunction = prevInFun;
      hasReturn = prevHasRet;
    }


    void AddParamas(Node node, List<Symbol> fnParams) 
    {
      if (node == null) return;
      Node currParam = (node.Name == "ParList") ? node.Children[0] : node.Children[1];
      Node nextParam  = (node.Name == "ParList") ? node.Children[1] : node.Children[2];

      string name = currParam.Children[0].Lexeme;
      if (symbolTable.LookupCurrent(name, CurrentScope.Peek()))
        Errors.Error_List.Add("Error: Identifier '" + name + "' already exists!");
      else {
        Symbol p = new Symbol(name, GetType(currParam.Children[2]), "Param", CurrentScope.Peek());       
        symbolTable.Add(p);
        fnParams.Add(p);
      }

      AddParamas(nextParam, fnParams);
    }

    void CheckArgs(List<Symbol> funExpectedParams, string name, Node arg) {
      List<string> types = new List<string>();
      GetArgTypes(arg, types);

      if (types.Count != funExpectedParams.Count) {
        Errors.Error_List.Add("Error: expected " + funExpectedParams.Count + " for function '" + name + "' but got " + types.Count);
        return;
      }

      for (int i = 0; i < types.Count; i++) {
        if (types[i] != null && funExpectedParams[i].Type != null) {
          if (types[i] != funExpectedParams[i].Type) {
            Errors.Error_List.Add("Error: argument " + (i+1) + " of '" + name + "' expects '" + funExpectedParams[i].Type + "', got '" + types[i] + "'.");
            return;
          }
        }
      }
    }

    bool CanAssign(string left, string right) {
      if (left == right) return true;

      if (left == "Float" && right == "Int") return true;
      
      // array Array<Int> and Array<Float> should work together
      if (left.startsWith("Array") && right.startsWith("Array")) {
        string tl = left.Remove(0, 6);
        tl = tl.Remove(tl.Length - 1);

        string tr = right.Remove(0, 6);
        tr = tr.Remove(tr.Length - 1);

        return CanAssign(tl, tr);
      }

      if (left == "String" && right == "Null") return true;

      return false;
    }

    void CheckAssign(string name, string left, Node valueExpr) {
      string val = HandleExpr(valueExpr);
      if (left == null || val == null)  return;

      if (!CanAssign(left, val)) {
        Errors.Error_List.Add("Error: can not assign '" + val + "' to '" + name + "' of type '" + left + "'");
      }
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
          bool dup = HandleDuplicate(node); 
          if (dup) {
            if (node.Name == "FunDec")
              HandleFnBody(node);
            else if (node.Name == "ClassDec")
              HandleClassBody(node);
            else if (node.Name == "ConDec")
              HandleConstructor(node);
          }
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

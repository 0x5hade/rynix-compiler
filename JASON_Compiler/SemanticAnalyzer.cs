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
    public string Scope; // 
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

    public bool Exists(string name, string CurrentScope)
    {   // check whether the table has the given name (variable or procedure)
      return Symbols.Any(s => s.Name == name && s.Scope == CurrentScope);
    }

    public void Add(Symbol symbol)
    {   // add new symbol (variable or procedure)
      Symbols.Add(symbol);
    }

    public Symbol Lookup(string name, Stack<string> scopeStack)
    {   // return the first element with this value or default element
      foreach (string scope in scopeStack) 
      {
        return Symbols.FirstOrDefault(s => s.Name == name && s.Scope == scope);
      }
    }
  }

  public class SemanticAnalyzer
  {
    public SymbolTable symbolTable = new SymbolTable();
    public Stack<string> CurrentScope = new Stack<string>(); // keep up with your scope (global, specific function, class name, etc...)
    public void StartSemanticAnalysis(Node root) 
    {
      // write you code here.
      CurrentScope.Push("Global"); 
      symbolTable = new SymbolTable();
      Analyze(root);
    }
    // Add any required functions for tree traverse
    void Expr_Resolve(Node node) {
      if (node == null) {
        return;
      }

      if (node.Name == )
    }

    void Analyze(Node node)
    {
      // write your code here and add any additional functions you need
      if (node == null) {
        return;
      }

      

    }
  }

}

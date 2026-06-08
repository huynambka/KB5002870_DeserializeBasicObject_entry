%{
   /// <summary>
   /// Gets the parsing result.
   /// </summary>
   public AstNode Result { get; private set; }

   /// <summary>
   /// Gets a value that indicates whether the query contains at least one explicit operator.
   /// </summary>
   public bool FoundOperator { get; private set; }

   public AstNode CreateAndNode(int pos, AstNode first, AstNode second)
   {
       // Repeated AND operators are collapsed to avoid a deep tree like AND(a, AND(b, ...))
       // TODO: Can be improved : the following code does not perform collapsing if the query
       // has nested expressions in the right operand of AND, e.g., a AND (b AND c)
       AstAndNode andNode = first as AstAndNode;

       if (andNode != null)
       {
           andNode.AddOperand(second);
       }
       else
       {
           andNode = new AstAndNode(TokenPosition(), first, second);
       }

       return andNode;
   }

   public AstNode CreateImplicitNode(int pos, AstNode first, AstNode second)
   {
       // Repeated implicit operators are collapsed to avoid a deep tree like IMPL(a, IMPL(b, ...))
       AstImplicitNode implNodeFirst = first as AstImplicitNode;
       AstImplicitNode implNodeSecond = second as AstImplicitNode;

       if (implNodeFirst != null)
       {
           if (implNodeSecond != null)
           {
               implNodeFirst.AddOperands(implNodeSecond.Operands);
           }
           else
           {
               implNodeFirst.AddOperand(second);
           }

           return implNodeFirst;
       }
       else if (implNodeSecond != null)
       {
           implNodeSecond.InsertOperand(0, first);
           return implNodeSecond;
       }
       else
       {
           return new AstImplicitNode(TokenPosition(), first, second);
       }
   }

   public AstNode CreateOrNode(int pos, AstNode first, AstNode second)
   {
       // Repeated OR operators are collapsed to avoid a deep tree like OR(a, OR(b, ...))
       // TODO: Can be improved : the following code does not perform collapsing if the query
       // has nested expressions in the right operand of OR, e.g., a OR (b OR c)
       AstOrNode orNode = first as AstOrNode;

       if (orNode != null)
       {
           orNode.AddOperand(second);
       }
       else
       {
           orNode = new AstOrNode(TokenPosition(), first, second);
       }

       return orNode;
   }

%}

%namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql
%using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree
%parsertype KqlToAstParser

%union {
   public string strValue;
   public AstNode nodeValue;
   public AstArgumentsNode argumentsValue;
   public AstStringNode stringNodeValue;
}

%token <strValue> QUOTED_STRING
%token <strValue> QUOTED_QUAL_STRING
%token <strValue> UNQUOTED_STRING
%token <strValue> UNQUOTED_QUAL_STRING
%token <strValue> IN_PROPERTY_PREFIX

%token <strValue> PROPERTY

%token <strValue> WORDS
%token <strValue> NEAR
%token <strValue> ONEAR
%token <strValue> NOT
%token <strValue> XRANK
%token <strValue> AND
%token <strValue> OR
%token <strValue> ALL
%token <strValue> ANY
%token <strValue> NONE

%token <strValue> EQUAL
%token <strValue> LPAR
%token <strValue> RPAR

%type <nodeValue> kql_expression
%type <nodeValue> expression
%type <nodeValue> expression_list
%type <nodeValue> operator_expression
%type <strValue> xrank_parameter_list
%type <strValue> xrank_parameter
%type <argumentsValue> proximity_param
%type <nodeValue> synonym
%type <argumentsValue> syn_list
%type <nodeValue> term
%type <nodeValue> all_restriction
%type <nodeValue> any_restriction
%type <nodeValue> none_restriction
%type <stringNodeValue> phrase
%type <nodeValue> qualified_phrase
%type <stringNodeValue> token
%type <stringNodeValue> qualified_token
%type <argumentsValue> arg_list
%type <stringNodeValue> arg
%type <nodeValue> basic_expression
%type <nodeValue> property_restriction

%left IMPL
%left OR 
%left AND 
%nonassoc LPAR RPAR     // The precedence of parentheses has been increased from lowest to <current> because with their former precedence value, they do not allow shifting in case of dangling AND and OR, e.g., (hi) OR (there) used to create an AndNode.
%left XRANK 
%left NEAR
%left ONEAR
%right NOT

%%

kql_expression
    : expression EOF { Result = $1; }
    | error
    ;

expression
    : expression_list
    | operator_expression
    ;

expression_list
    : operator_expression operator_expression %prec IMPL  { $$ = CreateImplicitNode(TokenPosition(), $1, $2); }
    | expression_list operator_expression %prec IMPL { $$ = CreateImplicitNode(TokenPosition(), $1, $2); }
    ;

operator_expression
    : operator_expression OR operator_expression
    { 
        FoundOperator = true;
        $$ = CreateOrNode(TokenPosition(), $1, $3); 
    }
    | operator_expression OR
    {
        FoundOperator = true;
        $$ = $1;
    }
    | operator_expression AND operator_expression
    { 
        FoundOperator = true;
        $$ = CreateAndNode(TokenPosition(), $1, $3); 
    }
    | operator_expression AND
    {
        FoundOperator = true;
        $$ = $1;
    }
    | operator_expression XRANK LPAR xrank_parameter_list RPAR operator_expression 
    { 
        $$ = new AstXrankNode(TokenPosition(), $4, $1, $6);
        FoundOperator = true;
    }
    | operator_expression NEAR operator_expression
    { 
        $$ = new AstNearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), $1, $3), null); 
        FoundOperator = true;
    }
    | operator_expression NEAR proximity_param operator_expression
    { 
        $$ = new AstNearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), $1, $4), $3); 
        FoundOperator = true;
    }
    | operator_expression ONEAR operator_expression
    { 
        $$ = new AstOnearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), $1, $3), null); 
        FoundOperator = true;
    }
    | operator_expression ONEAR proximity_param operator_expression
    { 
        $$ = new AstOnearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), $1, $4), $3); 
        FoundOperator = true;
    }
    | NOT operator_expression 
    { 
        FoundOperator = true;
        $$ = new AstNotNode(TokenPosition(), $2); 
    }
    | LPAR expression RPAR { $$ = $2; }
    | basic_expression { $$ = $1; }
    ;

xrank_parameter_list
    : xrank_parameter { $$ = $1; }
    | xrank_parameter_list xrank_parameter  
    { if ($1.EndsWith("=") || $2.StartsWith("=")) { $$ = $1 + $2; } else { $$ = $1 + " " + $2; } }
    ;

xrank_parameter
    : token { $$ = $1.TextValue; }
    | qualified_token 
    { 
        AstStringNode strNode = $1;
        switch (strNode.Qualified)
        {
            case QualifiedMode.Plus:
                $$ = '+' + $1.TextValue;   
                break;
            case QualifiedMode.Minus:
                $$ = '-' + $1.TextValue;
                break;
            default:
                $$ = $1.TextValue;
                break;
        }
    }
    | property_restriction { $$ = $1.TextValue; }
    ;

proximity_param
    : LPAR token RPAR { $$ = new AstArgumentsNode(TokenPosition(), $2); }
    | LPAR property_restriction RPAR { $$ = new AstArgumentsNode(TokenPosition(), $2); }
    | LPAR RPAR { $$ = null; }
    ;

basic_expression
    : phrase { $$ = $1; }
    | qualified_phrase { $$ = $1; }
    | qualified_token { $$ = $1; }
    | all_restriction { $$ = $1; }
    | any_restriction { $$ = $1; }
    | none_restriction { $$ = $1; }
    | property_restriction { $$ = $1; }
    | token { $$ = $1; }
    | synonym { $$ = $1; }
    ;

synonym
    : WORDS LPAR syn_list RPAR 
    { 
        FoundOperator = true;
        $$ = new AstWordsNode(TokenPosition(), $3); 
    }
    ;

syn_list
    : term { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | syn_list term  { $$ = $1.Add($2); }
    ;

term
    : token { $$ = $1; }
    | qualified_token { $$ = $1; }
    | phrase { $$ = $1; }
    | qualified_phrase { $$ = $1; }
    ;

all_restriction
    : ALL LPAR arg_list RPAR 
    { 
        $$ = new AstAllNode(TokenPosition(), $3);
        FoundOperator = true;
    }
    ;

any_restriction
    : ANY LPAR arg_list RPAR 
    { 
        $$ = new AstAnyNode(TokenPosition(), $3);
        FoundOperator = true;
    }
    ;

none_restriction
    : NONE LPAR arg_list RPAR 
    { 
        $$ = new AstNoneNode(TokenPosition(), $3);
        FoundOperator = true;
    }
    ;

arg_list
    : arg { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | arg_list arg  { $$ = $1.Add($2); }
    ;

arg
    : token { $$ = $1; }
    | phrase { $$ = $1; }
    ;

phrase
    : QUOTED_STRING
    {
        string text = $1.Substring(1, $1.Length - 2);
        $$ = new AstStringNode(TokenPosition(), StringUtils.Unescape(text), true, QualifiedMode.None); 
    }
    ;

qualified_phrase
    : QUOTED_QUAL_STRING 
    { 
        string text = $1;
        char first = text[0];

        QualifiedMode mode = QualifiedMode.None;
        if (first == '+')
        {
            mode = QualifiedMode.Plus;
            text = text.Substring(2, text.Length - 3);
        }
        else if (first == '-')
        {
            mode = QualifiedMode.Minus;
            text = text.Substring(2, text.Length - 3);
        }

        $$ = new AstStringNode(TokenPosition(), StringUtils.Unescape(text), true, mode); 
    }
    ;

token
    : UNQUOTED_STRING
    {
        $$ = new AstStringNode(TokenPosition(), $1, false, QualifiedMode.None); 
    }
    ;

qualified_token
    : UNQUOTED_QUAL_STRING 
    { 
        QualifiedMode mode = QualifiedMode.None;
        string text = $1;
        char first = text[0];

        if (first == '+')
        {
            mode = QualifiedMode.Plus;
            text = text.Substring(1);
        }
        else if (first == '-')
        {
            mode = QualifiedMode.Minus;
            text = text.Substring(1);
        }

        $$ = new AstStringNode(TokenPosition(), text, false, mode); 
    }
    ;

property_restriction
    : PROPERTY { $$ = new AstPropertyNode(TokenPosition(), $1); }
    | IN_PROPERTY_PREFIX expression RPAR  { $$ = new AstPropertyNode(TokenPosition(), $1, $2);  }
    ;

%%
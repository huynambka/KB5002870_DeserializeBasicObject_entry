%{
   public AstNode result = null;

   /// <summary>
   /// Creates an integer node or a string node.
   /// Handles cases where integer is too long for Int64 type.
   /// </summary>
   /// <param name="pos">The position.</param>
   /// <param name="text">The text to parse.</param>
   /// <returns>An integer node if integer parsing succeeds, a string node if not.</returns>
   public AstNode AstIntegerOrStringNode(int pos, string text) {
    long value;
    if (Int64.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)) {
        return new AstIntegerNode(pos, text, value);
    }
    return new AstStringNode(pos, text);
   }

%}

%namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql
%using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree
%using System.Globalization
%parsertype GqlToAstParser

%union {
   public string strValue;
   public long intValue;
   public AstNode nodeValue;
   public AstArgumentsNode argumentsValue;
   public AstParameterNode parameterValue;
   public AstScopeNode scopeValue;
   public AstStringNode stringNodeValue;
}

%token <strValue> INT
%token <strValue> FLOAT
%token <strValue> DECIMAL
%token <strValue> DATETIME
%token <strValue> GUID
%token <strValue> QUOTEDSTRING
%token <strValue> UNQUOTEDSTRING

%token <strValue> INTTYPE
%token <strValue> FLOATTYPE
%token <strValue> DECIMALTYPE
%token <strValue> DATETIMETYPE
%token <strValue> GUIDTYPE
%token <strValue> STRINGTYPE

%token <strValue> AND
%token <strValue> ANDNOT
%token <strValue> OR
%token <strValue> ACTOR
%token <strValue> ME
%token <strValue> NOT

%token <strValue> RANGE
%token <strValue> MAX
%token <strValue> MIN

%token <strValue> INOP
%token <strValue> LPAR
%token <strValue> RPAR
%token <strValue> COMMA
%token <strValue> ASSIGN

%type <nodeValue> gql_expression
%type <nodeValue> operator_expression
%type <nodeValue> basic_operator_expression
%type <nodeValue> paren_expression
%type <nodeValue> filter_expression
%type <nodeValue> filter_operator_expression
%type <nodeValue> filter_basic_operator_expression
%type <nodeValue> filter_paren_expression
%type <nodeValue> token
%type <nodeValue> actor_token
%type <nodeValue> basic_token
%type <nodeValue> and
%type <nodeValue> andnot
%type <nodeValue> or
%type <nodeValue> not
%type <nodeValue> filter_and
%type <nodeValue> filter_andnot
%type <nodeValue> filter_or
%type <nodeValue> filter_not
%type <nodeValue> actor
%type <argumentsValue> actor_params
%type <nodeValue> actor_param
%type <nodeValue> datetime_token
%type <nodeValue> explicit_datetime_token
%type <nodeValue> implicit_datetime_token
%type <stringNodeValue> datetime_arg
%type <nodeValue> int_token
%type <nodeValue> explicit_int_token
%type <nodeValue> implicit_int_token
%type <nodeValue> int_arg
%type <parameterValue> int_param
%type <nodeValue> float_token
%type <nodeValue> implicit_float_token
%type <nodeValue> explicit_float_token
%type <nodeValue> decimal_token
%type <nodeValue> implicit_decimal_token
%type <nodeValue> explicit_decimal_token
%type <nodeValue> string_token
%type <argumentsValue> string_token_params
%type <nodeValue> string_token_param
%type <nodeValue> string_token_param_value
%type <nodeValue> explicit_string_token
%type <nodeValue> implicit_string_token
%type <nodeValue> token_param
%type <nodeValue> token_param_value
%type <nodeValue> range_token
%type <argumentsValue> range_token_params
%type <nodeValue> range_token_param
%type <nodeValue> range_limit
%type <scopeValue> in_expression
%type <argumentsValue> multiple_gql_params
%type <argumentsValue> filter_multiple_gql_params
%type <stringNodeValue> quoted_string
%type <stringNodeValue> unquoted_string

%%

gql_expression
    : operator_expression { result = $1; }
    | paren_expression { result = $1; }
    | error
    ;

operator_expression
    : in_expression basic_operator_expression
    {
        $1.Expression = $2;
        $$ = $1;
    }
    | basic_operator_expression
    ;

basic_operator_expression
    : and
    | andnot
    | or
    | actor
    | not
    ;

paren_expression
    : LPAR gql_expression RPAR { $$ = $2; }
    | in_expression LPAR gql_expression RPAR
    {
        $1.Expression = $3;
        $$ = $1;
    }
    ;

token
    : in_expression basic_token
    {
        $1.Expression = $2;
        $$ = $1;
    }
    | basic_token
    ;

basic_token
    : datetime_token
    | float_token
    | decimal_token
    | int_token
    | range_token
    | string_token
    ;

and
    : AND LPAR multiple_gql_params RPAR { $$ = new AstAndNode(TokenPosition(), $3); }
    ;

andnot
    : ANDNOT LPAR multiple_gql_params RPAR { $$ = new AstAndNotNode(TokenPosition(), $3); }
    ;

or
    : OR LPAR multiple_gql_params RPAR { $$ = new AstOrNode(TokenPosition(), $3); }
    ;

not
    : NOT LPAR gql_expression RPAR { $$ = new AstNotNode(TokenPosition(), $3); }
    ;

filter_and
    : AND LPAR filter_multiple_gql_params RPAR { $$ = new AstAndNode(TokenPosition(), $3); }
    ;

filter_andnot
    : ANDNOT LPAR filter_multiple_gql_params RPAR { $$ = new AstAndNotNode(TokenPosition(), $3); }
    ;

filter_or
    : OR LPAR filter_multiple_gql_params RPAR { $$ = new AstOrNode(TokenPosition(), $3); }
    ;

filter_not
    : NOT LPAR filter_expression RPAR { $$ = new AstNotNode(TokenPosition(), $3); }
    ;

filter_expression
    : filter_operator_expression { $$ = $1; }
    | filter_paren_expression { $$ = $1; }
    | token { $$ = $1; }
    | error
    ;

filter_operator_expression
    : in_expression filter_basic_operator_expression
    {
        $1.Expression = $2;
        $$ = $1;
    }
    | filter_basic_operator_expression
    ;

filter_basic_operator_expression
    : filter_and
    | filter_andnot
    | filter_or
    | filter_not
    ;

filter_paren_expression
    : LPAR filter_expression RPAR { $$ = $2; }
    | in_expression LPAR filter_expression RPAR
    {
        $1.Expression = $3;
        $$ = $1;
    }
    ;

actor
    : ACTOR LPAR actor_params RPAR { $$ = new AstActorNode(TokenPosition(), $3); }
    ;

actor_params
    : actor_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | actor_params COMMA token_param { $$ = $1.Add($3); }
    | actor_params COMMA filter_expression { $$ = $1.Add($3); }
    ;

actor_token
    : in_expression int_token
    {
        $1.Expression = $2;
        $$ = $1;
    }
    | int_token
	| GUID { $$ = new AstGuidNode(TokenPosition(), $1); }
    | ME { $$ = new AstMeNode(TokenPosition()); }
    ;

actor_param
    : actor_token
    ;

string_token
	: explicit_string_token
    | implicit_string_token
  	;

string_token_params
    : string_token_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | string_token_params COMMA string_token_param { $$ = $1.Add($3); }
     ;

string_token_param
    : unquoted_string ASSIGN string_token_param_value { $$ = new AstParameterNode(TokenPosition(), $1, $3); }
    | token
    ;

string_token_param_value
    : quoted_string { $$ = $1; }
    | unquoted_string { $$ = $1; }
    | INT { $$ = new AstIntegerNode(TokenPosition(), $1); }
    ;

explicit_string_token
    : STRINGTYPE LPAR string_token_params RPAR { $$ = new AstStringNode(TokenPosition(), $3); }
    ;

implicit_string_token
    : quoted_string { $$ = $1; }
    | unquoted_string { $$ = $1; }
    ;

token_param
    : unquoted_string ASSIGN token_param_value { $$ = new AstParameterNode(TokenPosition(), $1, $3); }
    ;

token_param_value
    : INT { $$ = new AstIntegerNode(TokenPosition(), $1); }
    ;

float_token
    : explicit_float_token
    | implicit_float_token
    ;

implicit_float_token
	: FLOAT  { $$ = new AstFloatNode(TokenPosition(), $1); }
    ;

explicit_float_token
	: FLOATTYPE LPAR float_arg RPAR   { $$ = new AstFloatNode(TokenPosition(), $3.strValue); }
	;

float_arg
    : FLOAT
    | INT
    | MIN
    | MAX
    | QUOTEDSTRING
    ;

decimal_token
    : explicit_decimal_token
    | implicit_decimal_token
    ;

implicit_decimal_token
	: DECIMAL  { $$ = new AstDecimalNode(TokenPosition(), $1); }
    ;

explicit_decimal_token
	: DECIMALTYPE LPAR decimal_arg RPAR   { $$ = new AstDecimalNode(TokenPosition(), $3.strValue); }
	;

decimal_arg
    : DECIMAL
    | FLOAT
    | INT
    | MIN
    | MAX
    | QUOTEDSTRING
    ;


int_token
    : explicit_int_token
    | implicit_int_token
    ;

implicit_int_token
	: INT  { $$ = AstIntegerOrStringNode(TokenPosition(), $1); }
    ;

explicit_int_token
	: INTTYPE LPAR int_arg RPAR   { $$ = $3; }
	;

int_arg
    : INT { $$ = new AstIntegerNode(TokenPosition(), new AstStringNode(TokenPosition(), $1)); }
    | MIN { $$ = new AstIntegerNode(TokenPosition(), $1, Int64.MinValue); }
    | MAX { $$ = new AstIntegerNode(TokenPosition(), $1, Int64.MaxValue); }
    | quoted_string { $$ = new AstIntegerNode(TokenPosition(), $1); }
    | quoted_string COMMA int_param { $$ = new AstIntegerNode(TokenPosition(), $1, $3); }
    | int_param COMMA quoted_string { $$ = new AstIntegerNode(TokenPosition(), $3, $1); }
    ;

int_param
    : unquoted_string ASSIGN quoted_string { $$ = new AstParameterNode(TokenPosition(), $1, $3); }
    ;

datetime_token
    : explicit_datetime_token
    | implicit_datetime_token
    ;

explicit_datetime_token
	: DATETIMETYPE LPAR datetime_arg RPAR   { $$ = new AstDateTimeNode(TokenPosition(), $3); }
	;

implicit_datetime_token
    : DATETIME { $$ = new AstDateTimeNode(TokenPosition(), $1); }
    ;

datetime_arg
    : quoted_string { $$ = $1; }
    | MIN { $$ = new AstStringNode(TokenPosition(), $1, false); }
    | MAX { $$ = new AstStringNode(TokenPosition(), $1, false); }
    | DATETIME { $$ = new AstStringNode(TokenPosition(), $1, false); }
    ;

range_token
    : RANGE LPAR range_token_params RPAR { $$ = new AstRangeNode(TokenPosition(), $3); }
    ;

range_token_params
    : range_token_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | range_token_params COMMA range_token_param { $$ = $1.Add($3); }
    ;

range_token_param
    : unquoted_string ASSIGN unquoted_string { $$ = new AstParameterNode(TokenPosition(), $1, $3); }
    | unquoted_string ASSIGN quoted_string { $$ = new AstParameterNode(TokenPosition(), $1, $3); }
    | range_limit
    ;

range_limit
    : datetime_token
    | float_token
    | decimal_token
    | int_token
    | MIN { $$ = new AstRangeMinNode(TokenPosition()); }
    | MAX { $$ = new AstRangeMaxNode(TokenPosition()); }
    ;

in_expression
    : QUOTEDSTRING INOP { $$ = new AstScopeNode(TokenPosition(), $1); }
    | UNQUOTEDSTRING INOP { $$ = new AstScopeNode(TokenPosition(), $1); }
    ;

multiple_gql_params
    : gql_expression COMMA gql_expression { $$ = new AstArgumentsNode(TokenPosition(), $1, $3); }
    | multiple_gql_params COMMA gql_expression { $$ = $1.Add($3); }
    ;

filter_multiple_gql_params
    : filter_expression COMMA filter_expression { $$ = new AstArgumentsNode(TokenPosition(), $1, $3); }
    | filter_multiple_gql_params COMMA filter_expression { $$ = $1.Add($3); }
    ;

quoted_string
    : QUOTEDSTRING { $$ = new AstStringNode(TokenPosition(), $1, true); }
    ;

unquoted_string
    : UNQUOTEDSTRING { $$ = new AstStringNode(TokenPosition(), $1, false); }
    ;

%%

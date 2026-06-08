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

%namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing
%using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree
%using System.Globalization
%parsertype FqlToAstParser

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
%token <strValue> QUOTEDSTRING
%token <strValue> UNQUOTEDSTRING

%token <strValue> INTTYPE
%token <strValue> FLOATTYPE
%token <strValue> DECIMALTYPE
%token <strValue> DATETIMETYPE
%token <strValue> STRINGTYPE

%token <strValue> AND
%token <strValue> ANDNOT
%token <strValue> ANY
%token <strValue> WORDS
%token <strValue> OR
%token <strValue> RANK
%token <strValue> XRANK
%token <strValue> NEAR
%token <strValue> ONEAR
%token <strValue> NOT
%token <strValue> COUNT
%token <strValue> EQUALS
%token <strValue> STARTSWITH
%token <strValue> ENDSWITH
%token <strValue> FILTER
%token <strValue> PHRASE

%token <strValue> RANGE
%token <strValue> MAX
%token <strValue> MIN

%token <strValue> INOP
%token <strValue> LPAR
%token <strValue> RPAR
%token <strValue> COMMA
%token <strValue> ASSIGN

%type <nodeValue> fql_expression
%type <nodeValue> operator_expression
%type <nodeValue> basic_operator_expression
%type <nodeValue> paren_expression
%type <nodeValue> token
%type <nodeValue> basic_token
%type <nodeValue> and
%type <nodeValue> andnot
%type <nodeValue> any
%type <nodeValue> words
%type <nodeValue> or
%type <nodeValue> rank
%type <argumentsValue> rank_params
%type <nodeValue> rank_param
%type <nodeValue> xrank
%type <argumentsValue> xrank_params
%type <nodeValue> xrank_param
%type <nodeValue> xrank_param_value
%type <nodeValue> not
%type <nodeValue> count
%type <argumentsValue> count_params
%type <nodeValue> count_param
%type <nodeValue> near
%type <argumentsValue> near_params
%type <nodeValue> near_param
%type <nodeValue> onear
%type <argumentsValue> onear_params
%type <nodeValue> onear_param
%type <nodeValue> equals
%type <nodeValue> equals_param
%type <nodeValue> basic_equals_param
%type <nodeValue> starts_with
%type <nodeValue> basic_starts_with_param
%type <nodeValue> starts_with_param
%type <nodeValue> ends_with
%type <nodeValue> ends_with_param
%type <nodeValue> basic_ends_with_param
%type <nodeValue> filter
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
%type <nodeValue> explicit_string_token
%type <nodeValue> implicit_string_token
%type <argumentsValue> string_token_params
%type <nodeValue> string_token_param
%type <nodeValue> string_token_param_value
%type <nodeValue> phrase_token
%type <argumentsValue> phrase_token_params
%type <nodeValue> phrase_token_param
%type <nodeValue> phrase_token_param_value
%type <nodeValue> range_token
%type <argumentsValue> range_token_params
%type <nodeValue> range_token_param
%type <nodeValue> range_limit
%type <scopeValue> in_expression
%type <argumentsValue> multiple_fql_params
%type <stringNodeValue> quoted_string
%type <stringNodeValue> unquoted_string

%%

fql_expression
    : operator_expression { result = $1; }
    | paren_expression { result = $1; }
    | token { result = $1; }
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
    | any
    | words
    | or
    | rank
    | xrank
    | near
    | onear
    | not
    | equals
    | filter
    | starts_with
    | ends_with
    | count
    ;
    
paren_expression
    : LPAR fql_expression RPAR { $$ = $2; }
    | in_expression LPAR fql_expression RPAR 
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
    | phrase_token
    | range_token
    | string_token
    ;

and
    : AND LPAR multiple_fql_params RPAR { $$ = new AstAndNode(TokenPosition(), $3); }
    ;

andnot
    : ANDNOT LPAR multiple_fql_params RPAR { $$ = new AstAndNotNode(TokenPosition(), $3); }
    ;

any
    : ANY LPAR multiple_fql_params RPAR { $$ = new AstAnyNode(TokenPosition(), $3); }
    ;

words
    : WORDS LPAR multiple_fql_params RPAR { $$ = new AstWordsNode(TokenPosition(), $3); }
    ;

or
    : OR LPAR multiple_fql_params RPAR { $$ = new AstOrNode(TokenPosition(), $3); }
    ;

rank
    : RANK LPAR rank_params RPAR { $$ = new AstRankNode(TokenPosition(), $3); }
    ;

rank_params
    : rank_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | rank_params COMMA rank_param { $$ = $1.Add($3); }
    ;

rank_param
    : fql_expression
    ;

xrank
    : XRANK LPAR xrank_params RPAR { $$ = new AstXrankNode(TokenPosition(), $3); }
    ;

xrank_params
    : xrank_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | xrank_params COMMA xrank_param { $$ = $1.Add($3); }
    ;

xrank_param
    : unquoted_string ASSIGN xrank_param_value { $$ = new AstParameterNode(TokenPosition(), $1, $3); }
    | fql_expression
    ;

xrank_param_value
    : unquoted_string { $$ = $1; }
    | quoted_string { $$ = $1; }
    | INT { $$ = new AstIntegerNode(TokenPosition(), $1); }
    | FLOAT { $$ = new AstFloatNode(TokenPosition(), $1); }
    ;

near
    : NEAR LPAR near_params RPAR { $$ = new AstNearNode(TokenPosition(), $3); }
    ;

near_params
    : near_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | near_params COMMA near_param { $$ = $1.Add($3); }
    ;

near_param
    : unquoted_string ASSIGN INT { $$ = new AstParameterNode(TokenPosition(), $1, new AstIntegerNode(TokenPosition(), $3)); }
    | fql_expression
    ;

onear
    : ONEAR LPAR onear_params RPAR { $$ = new AstOnearNode(TokenPosition(), $3); }
    ;

onear_params
    : onear_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | onear_params COMMA onear_param { $$ = $1.Add($3); }
    ;

onear_param
    : unquoted_string ASSIGN INT { $$ = new AstParameterNode(TokenPosition(), $1, new AstIntegerNode(TokenPosition(), $3)); }
    | fql_expression
    ;

not
    : NOT LPAR fql_expression RPAR { $$ = new AstNotNode(TokenPosition(), $3); }
    ;

count
    : COUNT LPAR token count_params RPAR { $$ = new AstCountNode(TokenPosition(), $3, $4); }
    ;

count_params
    : COMMA count_param { $$ = new AstArgumentsNode(TokenPosition(), $2); }
    | count_params COMMA count_param { $$ = $1.Add($3); }
    ;

count_param
    : unquoted_string ASSIGN INT { $$ = new AstParameterNode(TokenPosition(), $1, new AstIntegerNode(TokenPosition(), $3)); }
    ;

equals
    : EQUALS LPAR equals_param RPAR { $$ = new AstEqualsNode(TokenPosition(), $3); }
    ;

equals_param
    : in_expression basic_equals_param
    {
        $1.Expression = $2;
        $$ = $1;
    }
    | basic_equals_param
    ;

basic_equals_param
    : string_token
    | phrase_token
    ;

starts_with
    : STARTSWITH LPAR starts_with_param RPAR { $$ = new AstStartsWithNode(TokenPosition(), $3); }
    ;

starts_with_param
    : in_expression basic_starts_with_param
    {
        $1.Expression = $2;
        $$ = $1;
    }
    | basic_starts_with_param
    ;

basic_starts_with_param
    : string_token
    | phrase_token
    ;

ends_with
    : ENDSWITH LPAR ends_with_param RPAR { $$ = new AstEndsWithNode(TokenPosition(), $3); }
    ;

ends_with_param
    : in_expression basic_ends_with_param
    {
        $1.Expression = $2;
        $$ = $1;
    }
    | basic_ends_with_param
    ;

basic_ends_with_param
    : string_token
    | phrase_token
    ;

filter
    : FILTER LPAR fql_expression RPAR { $$ = new AstFilterNode(TokenPosition(), $3); }
    ;

phrase_token
    : PHRASE LPAR phrase_token_params RPAR { $$ = new AstPhraseNode(TokenPosition(), $3); }
    ;

phrase_token_params
    : phrase_token_param { $$ = new AstArgumentsNode(TokenPosition(), $1); }
    | phrase_token_params COMMA phrase_token_param { $$ = $1.Add($3); }
    ;

phrase_token_param
    : unquoted_string ASSIGN phrase_token_param_value { $$ = new AstParameterNode(TokenPosition(), $1, $3); }
    | token
    ;

phrase_token_param_value
    : quoted_string { $$ = $1; }
    | unquoted_string { $$ = $1; }
    | INT { $$ = new AstIntegerNode(TokenPosition(), $1); }
    ;

string_token
	: explicit_string_token
	| implicit_string_token
	;

explicit_string_token
	: STRINGTYPE LPAR string_token_params RPAR { $$ = new AstStringNode(TokenPosition(), $3); }
    ;

implicit_string_token
    : quoted_string { $$ = $1; }
    | unquoted_string { $$ = $1; }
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

multiple_fql_params
    : fql_expression COMMA fql_expression { $$ = new AstArgumentsNode(TokenPosition(), $1, $3); }
    | multiple_fql_params COMMA fql_expression { $$ = $1.Add($3); }
    ;

quoted_string
    : QUOTEDSTRING { $$ = new AstStringNode(TokenPosition(), $1, true); }
    ;

unquoted_string
    : UNQUOTEDSTRING { $$ = new AstStringNode(TokenPosition(), $1, false); }
    ;

%%
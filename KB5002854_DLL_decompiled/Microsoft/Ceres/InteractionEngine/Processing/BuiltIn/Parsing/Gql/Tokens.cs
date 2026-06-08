namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;

public enum Tokens
{
	error = 1,
	EOF,
	INT,
	FLOAT,
	DECIMAL,
	DATETIME,
	GUID,
	QUOTEDSTRING,
	UNQUOTEDSTRING,
	INTTYPE,
	FLOATTYPE,
	DECIMALTYPE,
	DATETIMETYPE,
	GUIDTYPE,
	STRINGTYPE,
	AND,
	ANDNOT,
	OR,
	ACTOR,
	ME,
	NOT,
	RANGE,
	MAX,
	MIN,
	INOP,
	LPAR,
	RPAR,
	COMMA,
	ASSIGN
}

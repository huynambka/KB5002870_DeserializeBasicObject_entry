namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public enum Tokens
{
	error = 1,
	EOF,
	QUOTED_STRING,
	QUOTED_QUAL_STRING,
	UNQUOTED_STRING,
	UNQUOTED_QUAL_STRING,
	IN_PROPERTY_PREFIX,
	PROPERTY,
	WORDS,
	NEAR,
	ONEAR,
	NOT,
	XRANK,
	AND,
	OR,
	ALL,
	ANY,
	NONE,
	EQUAL,
	LPAR,
	RPAR,
	IMPL
}

using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AccessSqlExceptionMap : AccessExceptionMap
{
	private const string CHECK = "CHECK";

	private const string FOREIGNKEY = "FOREIGN KEY";

	private const string REFERENCE = "REFERENCE";

	private const string INSERT = "INSERT";

	private const string UPDATE = "UPDATE";

	private const string DELETE = "DELETE";

	private const string sqlTimeoutError = "Timeout expired\\.  The timeout period elapsed prior to completion of the operation or the server is not responding\\.";

	private const string sqlError102 = "Incorrect syntax near (.+)\\.";

	private const string sqlError107 = "The column prefix (.+) does not match with a table name or alias name used in the query\\.";

	private const string sqlError128 = "The name (.+) is not permitted in this context\\. Valid expressions are constants, constant expressions, and \\(in some contexts\\) variables\\. Column names are not permitted\\.";

	private const string sqlError130 = "Cannot perform an aggregate function on an expression containing an aggregate or a subquery\\.";

	private const string sqlError192 = "The scale must be less than or equal to the precision\\.";

	private const string sqlError201 = "Procedure or function (.+) expects parameter (.+), which was not supplied\\.";

	private const string sqlError203 = "The name (.+) is not a valid identifier\\.";

	private const string sqlError206 = "Operand type clash: (.+) is incompatible with (.+)";

	private const string sqlError207 = "Invalid column name (.+)\\.";

	private const string sqlError208 = "Invalid object name (.+)\\.";

	private const string sqlError209 = "Ambiguous column name (.+)\\.";

	private const string sqlError214 = "Procedure expects parameter (.+) of type (.+)\\.";

	private const string sqlError216 = "Parameters were not supplied for the function (.+)\\.";

	private const string sqlError217 = "Maximum stored procedure, function, trigger, or view nesting level exceeded \\(limit (.+)\\)\\.";

	private const string sqlError220 = "Arithmetic overflow error for data type (.+), value = (.+)\\.";

	private const string sqlError229 = "The (.+) permission was denied on the object (.+), database (.+), schema (.+)\\.";

	private const string sqlError233 = "The column (.+) in table (.+) cannot be null\\.";

	private const string sqlError241 = "Conversion failed when converting date and/or time from character string\\.";

	private const string sqlError242 = "The conversion of a (.+) data type to a (.+) data type resulted in an out-of-range value\\.";

	private const string sqlError245 = "Conversion failed when converting the (.+) value (.+) to data type (.+)\\.";

	private const string sqlError256 = "The data type (.+) is invalid for the (.+) function. Allowed types are: char/varchar, nchar/nvarchar, and binary/varbinary\\.";

	private const string sqlError257 = "Implicit conversion from data type (.+) to (.+) is not allowed. Use the CONVERT function to run this query\\.";

	private const string sqlError260 = "Disallowed implicit conversion from data type (.+) to data type (.+), table (.+), column (.+). Use the CONVERT function to run this query\\.";

	private const string sqlError262 = "(.+) permission denied in database (.+)\\.";

	private const string sqlError267 = "Object (.+) cannot be found\\.";

	private const string sqlError271 = "The column \"(.+)\" cannot be modified because it is either a computed column or is the result of a UNION operator\\.";

	private const string sqlError289 = "Cannot construct data type (.+), some of the arguments have values which are not valid\\.";

	private const string sqlError313 = "An insufficient number of arguments were supplied for the procedure or function (.+)\\.";

	private const string sqlError402 = "The data types (.+) and (.+) are incompatible in the (.+) operator\\.";

	private const string sqlError403 = "Invalid operator for data type. Operator equals (.+), type equals (.+)\\.";

	private const string sqlError421 = "The (.+) data type cannot be selected as DISTINCT because it is not comparable\\.";

	private const string sqlError515 = "Cannot insert the value NULL into column (.+), table (.+); column does not allow nulls. (.+) fails\\.";

	private const string sqlError517 = "Adding a value to a (.+) column caused an overflow\\.";

	private const string sqlError518 = "Cannot convert data type (.+) to (.+)\\.";

	private const string sqlError529 = "Explicit conversion from data type (.+) to (.+) is not allowed\\.";

	private const string sqlError535 = "The datediff function resulted in an overflow. The number of dateparts separating two date/time instances is too large. Try to use datediff with a less precise datepart\\.";

	private const string sqlError536 = "Invalid length parameter passed to the (.+) function\\.";

	private const string sqlError537 = "Invalid length parameter passed to the LEFT or SUBSTRING function\\.";

	private const string sqlError542 = "An invalid datetime value was encountered. Value exceeds the year 9999\\.";

	private const string sqlError1004 = "Invalid column prefix (.+): No table name specified\\.";

	private const string sqlError1101 = "Could not allocate a new page for database '(.+)' because of insufficient disk space in filegroup '(.+)'\\. Create the necessary space by dropping objects in the filegroup, adding additional files to the filegroup, or setting autogrowth on for existing files in the filegroup\\.";

	private const string sqlError1105 = "Could not allocate space for object (.+) in database '(.+)' because the '(.+)' filegroup is full\\. Create disk space by deleting unneeded files, dropping objects in the filegroup, adding additional files to the filegroup, or setting autogrowth on for existing files in the filegroup\\.";

	private const string sqlError1505 = "The CREATE UNIQUE INDEX statement terminated because a duplicate key was found for the object name (.+) and the index name (.+). The duplicate key value is (.+)\\.";

	private const string sqlError1715 = "Foreign key (.+) creation failed. Only NO ACTION referential update action is allowed for referencing computed column (.+)\\.";

	private const string sqlError1759 = "Computed column '(.+)' in table '(.+)' is not allowed to be used in another computed-column definition\\.";

	private const string sqlError1765 = "Foreign key (.+) creation failed. Only NO ACTION and CASCADE referential delete actions are allowed for referencing computed column (.+)\\.";

	private const string sqlError1778 = "Column (.+) is not the same data type as referencing column (.+) in foreign key (.+)\\.";

	private const string sqlError1785 = "Introducing FOREIGN KEY constraint (.+) on table (.+) may cause cycles or multiple cascade paths. Specify ON DELETE NO ACTION or ON UPDATE NO ACTION, or modify other FOREIGN KEY constraints\\.";

	private const string sqlError1919 = "Column (.+) in table (.+) is of a type that is invalid for use as a key column in an index\\.";

	private const string sqlError2114 = "Column (.+) cannot be used in an IF UPDATE clause because it is a computed column\\.";

	private const string sqlError2364 = "(.+) Cannot implicitly convert from (.+) to (.+)";

	private const string sqlError2365 = "(.+) Cannot explicitly convert from (.+) to (.+)";

	private const string sqlError2506 = "Could not find a table or object name (.+) in database (.+)\\.";

	private const string sqlError2601 = "Cannot insert duplicate key row in object (.+) with unique index (.+)\\.";

	private const string sqlError2627 = "Violation of (.+) constraint (.+). Cannot insert duplicate key in object (.+)\\.";

	private const string sqlError2714 = "There is already an object named (.+) in the database\\.";

	private const string sqlError2812 = "Could not find stored procedure (.+)\\.";

	private const string sqlError3250 = "The value (.+) is not within range for the (.+) parameter\\.";

	private const string sqlError3623 = "An invalid floating point operation occurred\\.";

	private const string sqlError3726 = "Could not drop object (.+) because it is referenced by a FOREIGN KEY constraint\\.";

	private const string sqlError3906 = "Failed to update database (.+) because the database is read-only\\.";

	private const string sqlError4104 = "The multi-part identifier (.+) could not be bound\\.";

	private const string sqlError4121 = "Cannot find either column (.+) or the user-defined function or aggregate (.+), or the name is ambiguous\\.";

	private const string sqlError4145 = "An expression of non-boolean type specified in a context where a condition is expected, near (.+)\\.";

	private const string sqlError4405 = "View or function (.+) is not updatable because the modification affects multiple base tables\\.";

	private const string sqlError4429 = "View or function (.+) contains a self-reference\\.";

	private const string sqlError4506 = "Column names in each view or function must be unique. Column name (.+) in view or function (.+) is specified more than once\\.";

	private const string sqlError4511 = "Create View or Function failed because no column name was specified for column (.+)\\.";

	private const string sqlError4615 = "Invalid column name (.+)\\.";

	private const string sqlError4701 = "Cannot find the object '(.+)' because it does not exist or you do not have permissions\\.";

	private const string sqlError4901 = "ALTER TABLE only allows columns to be added that can contain nulls, or have a DEFAULT definition specified, or the column being added is an identity or timestamp column, or alternatively if none of the previous conditions are satisfied the table must be empty to allow addition of this column. Column (.+) cannot be added to non-empty table (.+) because it does not satisfy these conditions\\.";

	private const string sqlError4902 = "Cannot find the object '(.+)' because it does not exist or you do not have permissions\\.";

	private const string sqlError4922 = "(.+) failed because one or more objects access this column\\.";

	private const string sqlError4924 = "(.+) failed because column (.+) does not exist in table (.+)\\.";

	private const string sqlError5074 = "The (.+) '(.+)' is dependent on (.+) '(.+)'\\.";

	private const string sqlError7666 = "User does not have permission to perform this action\\.";

	private const string sqlError7704 = "The type (.+) is not valid for this operation\\.";

	private const string sqlError8114 = "Error converting data type (.+) to (.+)\\.";

	private const string sqlError8115 = "Arithmetic overflow error converting (.+) to data type (.+)\\.";

	private const string sqlError8116 = "Argument data type (.+) is invalid for argument (.+) of (.+) function\\.";

	private const string sqlError8117 = "Operand data type (.+) is invalid for (.+) operator\\.";

	private const string sqlError8120 = "Column (.+) is invalid in the select list because it is not contained in either an aggregate function or the GROUP BY clause\\.";

	private const string sqlError8121 = "Column (.+) is invalid in the HAVING clause because it is not contained in either an aggregate function or the GROUP BY clause\\.";

	private const string sqlError8127 = "Column (.+) is invalid in the ORDER BY clause because it is not contained in either an aggregate function or the GROUP BY clause\\.";

	private const string sqlError8134 = "Divide by zero error encountered\\.";

	private const string sqlError8152 = "String or binary data would be truncated\\.";

	private const string sqlError9810 = "The datepart (.+) is not supported by date function (.+) for data type (.+)\\.";

	private const string sqlError15335 = "Error: The new name (.+) is already in use as a (.+) name and would cause a duplicate that is not permitted\\.";

	private const string sqlError17142 = "SQL Server service has been paused\\. No new connections will be allowed\\. To resume the service, use SQL Computer Manager or the Services application in Control Panel\\.";

	private const string sqlError40188 = "Failed to update database (.+) because it is switched to read-only to enforce disaster recovery RPO\\.";

	private const string sqlError40544 = "The database(.+)has reached its size quota\\. Partition or delete data, drop indexes, or consult the documentation for possible resolutions\\.";

	private const string sqlError40682 = "Failed to update database '(.+)' because the database is an active secondary database\\.";

	private const string raiseError50001 = "Circular reference caused by (.+)\\.";

	private const string raiseError50002 = "Failed to upgrade the application to the latest version\\.";

	private const string raiseError50003 = "The record source (.+) specified on this form does not exist\\.";

	private const string raiseError50004 = "The application is currently saving the changes from another operation\\. Please try again momentarily\\.";

	private const string raiseError50005 = "Sorry, the object couldn't be deleted because another user has modified it\\.";

	private const string raiseError50006 = "(.+) cannot be saved because someone else has made changes to it\\.";

	private const string raiseError50007 = "Object cannot be found\\.";

	private const string raiseError50008 = "The application contains one or more objects with an invalid definition\\. Verify that \\[(.+)\\] has a valid definition before proceeding\\.";

	private const string raiseError50009 = "This app has been locked down by its developer so that no changes can be made\\. Sorry!";

	private Dictionary<int, ExceptionMapper> m_exceptionMap;

	private HashSet<int> m_systemWarningNumbers;

	private HashSet<int> m_systemErrorNumbers;

	private readonly bool m_isHighSeverity;

	protected List<ExceptionMapper> m_sqlExceptionList;

	internal List<ExceptionMapper> SqlExceptionList
	{
		get
		{
			if (m_sqlExceptionList == null)
			{
				m_sqlExceptionList = new List<ExceptionMapper>();
				foreach (int item in m_exceptionMap.Keys.Where((int key) => key > 0))
				{
					m_sqlExceptionList.Add(m_exceptionMap[item]);
				}
			}
			return m_sqlExceptionList;
		}
	}

	internal bool DesignTime { get; private set; }

	private void InitializeExceptionMap()
	{
		m_exceptionMap = new Dictionary<int, ExceptionMapper>
		{
			{
				-2,
				new ExceptionMapper("Timeout expired\\.  The timeout period elapsed prior to completion of the operation or the server is not responding\\.", AccessServerMessageId.AccessSqlException_SqlConnectionTimeout)
			},
			{
				102,
				new ExceptionMapper("Incorrect syntax near (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError102)
			},
			{
				107,
				new ExceptionMapper("The column prefix (.+) does not match with a table name or alias name used in the query\\.", AccessServerMessageId.AccessSqlException_SqlError107)
			},
			{
				128,
				new ExceptionMapper("The name (.+) is not permitted in this context\\. Valid expressions are constants, constant expressions, and \\(in some contexts\\) variables\\. Column names are not permitted\\.", AccessServerMessageId.AccessSqlException_SqlError128)
			},
			{
				130,
				new ExceptionMapper("Cannot perform an aggregate function on an expression containing an aggregate or a subquery\\.", AccessServerMessageId.AccessSqlException_SqlError130)
			},
			{
				192,
				new ExceptionMapper("The scale must be less than or equal to the precision\\.", AccessServerMessageId.AccessSqlException_SqlError192)
			},
			{
				201,
				new ExceptionMapper("Procedure or function (.+) expects parameter (.+), which was not supplied\\.", AccessServerMessageId.AccessSqlException_SqlError201)
			},
			{
				203,
				new ExceptionMapper("The name (.+) is not a valid identifier\\.", AccessServerMessageId.AccessSqlException_ObjectNotFound)
			},
			{
				206,
				new ExceptionMapper("Operand type clash: (.+) is incompatible with (.+)", AccessServerMessageId.AccessSqlException_SqlError206)
			},
			{
				207,
				new ExceptionMapper("Invalid column name (.+)\\.", AccessServerMessageId.AccessSqlException_InvalidFieldName)
			},
			{
				208,
				new ExceptionMapper("Invalid object name (.+)\\.", AccessServerMessageId.AccessSqlException_InvalidObjectName)
			},
			{
				209,
				new ExceptionMapper("Ambiguous column name (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError209)
			},
			{
				214,
				new ExceptionMapper("Procedure expects parameter (.+) of type (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError214)
			},
			{
				216,
				new ExceptionMapper("Parameters were not supplied for the function (.+)\\.", AccessServerMessageId.AccessSqlException_NoQueryParameters)
			},
			{
				217,
				new ExceptionMapper("Maximum stored procedure, function, trigger, or view nesting level exceeded \\(limit (.+)\\)\\.", AccessServerMessageId.AccessSqlException_SqlError217)
			},
			{
				220,
				new ExceptionMapper("Arithmetic overflow error for data type (.+), value = (.+)\\.", AccessServerMessageId.AccessSqlException_CalculationCannotbeStored)
			},
			{
				229,
				new ExceptionMapper("The (.+) permission was denied on the object (.+), database (.+), schema (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError229)
			},
			{
				233,
				new ExceptionMapper("The column (.+) in table (.+) cannot be null\\.", AccessServerMessageId.AccessSqlException_FieldNoValue)
			},
			{
				241,
				new ExceptionMapper("Conversion failed when converting date and/or time from character string\\.", AccessServerMessageId.AccessSqlException_SqlError241)
			},
			{
				242,
				new ExceptionMapper("The conversion of a (.+) data type to a (.+) data type resulted in an out-of-range value\\.", AccessServerMessageId.AccessSqlException_CalculationCannotbeStored)
			},
			{
				245,
				new ExceptionMapper("Conversion failed when converting the (.+) value (.+) to data type (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError245)
			},
			{
				256,
				new ExceptionMapper("The data type (.+) is invalid for the (.+) function. Allowed types are: char/varchar, nchar/nvarchar, and binary/varbinary\\.", AccessServerMessageId.AccessSqlException_SqlError256)
			},
			{
				257,
				new ExceptionMapper("Implicit conversion from data type (.+) to (.+) is not allowed. Use the CONVERT function to run this query\\.", AccessServerMessageId.AccessSqlException_SqlError257)
			},
			{
				260,
				new ExceptionMapper("Disallowed implicit conversion from data type (.+) to data type (.+), table (.+), column (.+). Use the CONVERT function to run this query\\.", AccessServerMessageId.AccessSqlException_SqlError260)
			},
			{
				262,
				new ExceptionMapper("(.+) permission denied in database (.+)\\.", AccessServerMessageId.AccessSqlException_PermissionDenied)
			},
			{
				267,
				new ExceptionMapper("Object (.+) cannot be found\\.", AccessServerMessageId.AccessSqlException_ObjectNotFound)
			},
			{
				271,
				new ExceptionMapper("The column \"(.+)\" cannot be modified because it is either a computed column or is the result of a UNION operator\\.", AccessServerMessageId.AccessSqlException_SqlError271)
			},
			{
				289,
				new ExceptionMapper("Cannot construct data type (.+), some of the arguments have values which are not valid\\.", AccessServerMessageId.AccessSqlException_SqlError289)
			},
			{
				313,
				new ExceptionMapper("An insufficient number of arguments were supplied for the procedure or function (.+)\\.", AccessServerMessageId.AccessSqlException_NoQueryParameters)
			},
			{
				402,
				new ExceptionMapper("The data types (.+) and (.+) are incompatible in the (.+) operator\\.", AccessServerMessageId.AccessSqlException_SqlError402)
			},
			{
				403,
				new ExceptionMapper("Invalid operator for data type. Operator equals (.+), type equals (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError403)
			},
			{
				421,
				new ExceptionMapper("The (.+) data type cannot be selected as DISTINCT because it is not comparable\\.", AccessServerMessageId.AccessSqlException_SqlError421)
			},
			{
				515,
				new ExceptionMapper("Cannot insert the value NULL into column (.+), table (.+); column does not allow nulls. (.+) fails\\.", AccessServerMessageId.AccessSqlException_FieldNoValue)
			},
			{
				517,
				new ExceptionMapper("Adding a value to a (.+) column caused an overflow\\.", AccessServerMessageId.AccessSqlException_CalculationCannotbeStored)
			},
			{
				518,
				new ExceptionMapper("Cannot convert data type (.+) to (.+)\\.", AccessServerMessageId.AccessSqlException_DataTypeConversionMismatch)
			},
			{
				529,
				new ExceptionMapper("Explicit conversion from data type (.+) to (.+) is not allowed\\.", AccessServerMessageId.AccessSqlException_DataTypeConversionMismatch)
			},
			{
				535,
				new ExceptionMapper("The datediff function resulted in an overflow. The number of dateparts separating two date/time instances is too large. Try to use datediff with a less precise datepart\\.", AccessServerMessageId.AccessSqlException_SqlError535)
			},
			{
				536,
				new ExceptionMapper("Invalid length parameter passed to the (.+) function\\.", AccessServerMessageId.AccessSqlException_InvalidLengthParameter)
			},
			{
				537,
				new ExceptionMapper("Invalid length parameter passed to the LEFT or SUBSTRING function\\.", AccessServerMessageId.AccessSqlException_InvalidLengthParameter)
			},
			{
				542,
				new ExceptionMapper("An invalid datetime value was encountered. Value exceeds the year 9999\\.", AccessServerMessageId.AccessSqlException_SqlError542)
			},
			{
				1004,
				new ExceptionMapper("Invalid column prefix (.+): No table name specified\\.", AccessServerMessageId.AccessSqlException_SqlError1004)
			},
			{
				1101,
				new ExceptionMapper("Could not allocate a new page for database '(.+)' because of insufficient disk space in filegroup '(.+)'\\. Create the necessary space by dropping objects in the filegroup, adding additional files to the filegroup, or setting autogrowth on for existing files in the filegroup\\.", AccessServerMessageId.AccessSqlException_SqlError40544)
			},
			{
				1105,
				new ExceptionMapper("Could not allocate space for object (.+) in database '(.+)' because the '(.+)' filegroup is full\\. Create disk space by deleting unneeded files, dropping objects in the filegroup, adding additional files to the filegroup, or setting autogrowth on for existing files in the filegroup\\.", AccessServerMessageId.AccessSqlException_SqlError40544)
			},
			{
				1505,
				new ExceptionMapper("The CREATE UNIQUE INDEX statement terminated because a duplicate key was found for the object name (.+) and the index name (.+). The duplicate key value is (.+)\\.", AccessServerMessageId.AccessSqlException_DuplicateConstraintValue)
			},
			{
				1715,
				new ExceptionMapper("Foreign key (.+) creation failed. Only NO ACTION referential update action is allowed for referencing computed column (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError1715)
			},
			{
				1759,
				new ExceptionMapper("Computed column '(.+)' in table '(.+)' is not allowed to be used in another computed-column definition\\.", AccessServerMessageId.AccessSqlException_SqlError1759)
			},
			{
				1765,
				new ExceptionMapper("Foreign key (.+) creation failed. Only NO ACTION and CASCADE referential delete actions are allowed for referencing computed column (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError1765)
			},
			{
				1778,
				new ExceptionMapper("Column (.+) is not the same data type as referencing column (.+) in foreign key (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError1778)
			},
			{
				1785,
				new ExceptionMapper("Introducing FOREIGN KEY constraint (.+) on table (.+) may cause cycles or multiple cascade paths. Specify ON DELETE NO ACTION or ON UPDATE NO ACTION, or modify other FOREIGN KEY constraints\\.", AccessServerMessageId.AccessSqlException_SqlError1785)
			},
			{
				1919,
				new ExceptionMapper("Column (.+) in table (.+) is of a type that is invalid for use as a key column in an index\\.", AccessServerMessageId.AccessSqlException_SqlError1919)
			},
			{
				2114,
				new ExceptionMapper("Column (.+) cannot be used in an IF UPDATE clause because it is a computed column\\.", AccessServerMessageId.AccessSqlException_SqlError2114)
			},
			{
				2364,
				new ExceptionMapper("(.+) Cannot implicitly convert from (.+) to (.+)", AccessServerMessageId.AccessSqlException_SqlError2364)
			},
			{
				2365,
				new ExceptionMapper("(.+) Cannot explicitly convert from (.+) to (.+)", AccessServerMessageId.AccessSqlException_SqlError2365)
			},
			{
				2506,
				new ExceptionMapper("Could not find a table or object name (.+) in database (.+)\\.", AccessServerMessageId.AccessSqlException_ObjectNotFound)
			},
			{
				2601,
				new ExceptionMapper("Cannot insert duplicate key row in object (.+) with unique index (.+)\\.", AccessServerMessageId.AccessSqlException_DuplicateConstraintValue)
			},
			{
				2627,
				new ExceptionMapper("Violation of (.+) constraint (.+). Cannot insert duplicate key in object (.+)\\.", AccessServerMessageId.AccessSqlException_DuplicateConstraintValue)
			},
			{
				2714,
				new ExceptionMapper("There is already an object named (.+) in the database\\.", AccessServerMessageId.AccessSqlException_ObjectAlreadyExists)
			},
			{
				2812,
				new ExceptionMapper("Could not find stored procedure (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError2812)
			},
			{
				3250,
				new ExceptionMapper("The value (.+) is not within range for the (.+) parameter\\.", AccessServerMessageId.AccessSqlException_SqlError3250)
			},
			{
				3623,
				new ExceptionMapper("An invalid floating point operation occurred\\.", AccessServerMessageId.AccessSqlException_SqlError3623)
			},
			{
				3726,
				new ExceptionMapper("Could not drop object (.+) because it is referenced by a FOREIGN KEY constraint\\.", AccessServerMessageId.AccessSqlException_SqlError3726)
			},
			{
				3906,
				new ExceptionMapper("Failed to update database (.+) because the database is read-only\\.", AccessServerMessageId.AccessSqlException_SqlError3906)
			},
			{
				4104,
				new ExceptionMapper("The multi-part identifier (.+) could not be bound\\.", AccessServerMessageId.TableException_InvalidFieldInExpression)
			},
			{
				4121,
				new ExceptionMapper("Cannot find either column (.+) or the user-defined function or aggregate (.+), or the name is ambiguous\\.", AccessServerMessageId.AccessSqlException_SqlError4121)
			},
			{
				4145,
				new ExceptionMapper("An expression of non-boolean type specified in a context where a condition is expected, near (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError4145)
			},
			{
				4405,
				new ExceptionMapper("View or function (.+) is not updatable because the modification affects multiple base tables\\.", AccessServerMessageId.AccessSqlException_SqlError4405)
			},
			{
				4429,
				new ExceptionMapper("View or function (.+) contains a self-reference\\.", AccessServerMessageId.AccessSqlException_SqlError4429)
			},
			{
				4506,
				new ExceptionMapper("Column names in each view or function must be unique. Column name (.+) in view or function (.+) is specified more than once\\.", AccessServerMessageId.AccessSqlException_SqlError4506)
			},
			{
				4511,
				new ExceptionMapper("Create View or Function failed because no column name was specified for column (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError4511)
			},
			{
				4615,
				new ExceptionMapper("Invalid column name (.+)\\.", AccessServerMessageId.AccessSqlException_InvalidFieldName)
			},
			{
				4701,
				new ExceptionMapper("Cannot find the object '(.+)' because it does not exist or you do not have permissions\\.", AccessServerMessageId.AccessSqlException_ObjectNotFound)
			},
			{
				4901,
				new ExceptionMapper("ALTER TABLE only allows columns to be added that can contain nulls, or have a DEFAULT definition specified, or the column being added is an identity or timestamp column, or alternatively if none of the previous conditions are satisfied the table must be empty to allow addition of this column. Column (.+) cannot be added to non-empty table (.+) because it does not satisfy these conditions\\.", AccessServerMessageId.AccessSqlException_SqlError4901)
			},
			{
				4902,
				new ExceptionMapper("Cannot find the object '(.+)' because it does not exist or you do not have permissions\\.", AccessServerMessageId.AccessSqlException_ObjectNotFound)
			},
			{
				4922,
				new ExceptionMapper("(.+) failed because one or more objects access this column\\.", AccessServerMessageId.AccessSqlException_SqlError4922)
			},
			{
				4924,
				new ExceptionMapper("(.+) failed because column (.+) does not exist in table (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError4924)
			},
			{
				5074,
				new ExceptionMapper("The (.+) '(.+)' is dependent on (.+) '(.+)'\\.", AccessServerMessageId.AccessSqlException_SqlError5074)
			},
			{
				7666,
				new ExceptionMapper("User does not have permission to perform this action\\.", AccessServerMessageId.AccessSqlException_PermissionDenied)
			},
			{
				7704,
				new ExceptionMapper("The type (.+) is not valid for this operation\\.", AccessServerMessageId.AccessSqlException_SqlError7704)
			},
			{
				8114,
				new ExceptionMapper("Error converting data type (.+) to (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError8114)
			},
			{
				8115,
				new ExceptionMapper("Arithmetic overflow error converting (.+) to data type (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError8115)
			},
			{
				8116,
				new ExceptionMapper("Argument data type (.+) is invalid for argument (.+) of (.+) function\\.", AccessServerMessageId.AccessSqlException_SqlError8116)
			},
			{
				8117,
				new ExceptionMapper("Operand data type (.+) is invalid for (.+) operator\\.", AccessServerMessageId.AccessSqlException_SqlError8117)
			},
			{
				8120,
				new ExceptionMapper("Column (.+) is invalid in the select list because it is not contained in either an aggregate function or the GROUP BY clause\\.", AccessServerMessageId.AccessSqlException_MissingExpressionInAggregateFunction)
			},
			{
				8121,
				new ExceptionMapper("Column (.+) is invalid in the HAVING clause because it is not contained in either an aggregate function or the GROUP BY clause\\.", AccessServerMessageId.AccessSqlException_MissingExpressionInAggregateFunction)
			},
			{
				8127,
				new ExceptionMapper("Column (.+) is invalid in the ORDER BY clause because it is not contained in either an aggregate function or the GROUP BY clause\\.", AccessServerMessageId.AccessSqlException_MissingExpressionInAggregateFunction)
			},
			{
				8134,
				new ExceptionMapper("Divide by zero error encountered\\.", AccessServerMessageId.AccessSqlException_SqlError8134)
			},
			{
				8152,
				new ExceptionMapper("String or binary data would be truncated\\.", AccessServerMessageId.AccessSqlException_SqlError8152)
			},
			{
				9810,
				new ExceptionMapper("The datepart (.+) is not supported by date function (.+) for data type (.+)\\.", AccessServerMessageId.AccessSqlException_SqlError9810)
			},
			{
				15335,
				new ExceptionMapper("Error: The new name (.+) is already in use as a (.+) name and would cause a duplicate that is not permitted\\.", AccessServerMessageId.AccessSqlException_ObjectAlreadyExists)
			},
			{
				17142,
				new ExceptionMapper("SQL Server service has been paused\\. No new connections will be allowed\\. To resume the service, use SQL Computer Manager or the Services application in Control Panel\\.", AccessServerMessageId.AccessSqlException_SqlError17142)
			},
			{
				40188,
				new ExceptionMapper("Failed to update database (.+) because it is switched to read-only to enforce disaster recovery RPO\\.", AccessServerMessageId.AccessSqlException_SqlError40682)
			},
			{
				40544,
				new ExceptionMapper("The database(.+)has reached its size quota\\. Partition or delete data, drop indexes, or consult the documentation for possible resolutions\\.", AccessServerMessageId.AccessSqlException_SqlError40544)
			},
			{
				40682,
				new ExceptionMapper("Failed to update database '(.+)' because the database is an active secondary database\\.", AccessServerMessageId.AccessSqlException_SqlError40682)
			},
			{
				-515,
				new ExceptionMapper("Cannot insert the value NULL into column (.+), table (.+); column does not allow nulls. (.+) fails\\.", AccessServerMessageId.AccessSqlException_FieldNoValueDesignTime)
			},
			{
				50001,
				new ExceptionMapper("Circular reference caused by (.+)\\.", AccessServerMessageId.AccessSqlException_CustomError50001)
			},
			{
				50002,
				new ExceptionMapper("Failed to upgrade the application to the latest version\\.", AccessServerMessageId.UpgradeFailed)
			},
			{
				50003,
				new ExceptionMapper("The record source (.+) specified on this form does not exist\\.", AccessServerMessageId.AccessSqlException_CustomError50003)
			},
			{
				50004,
				new ExceptionMapper("The application is currently saving the changes from another operation\\. Please try again momentarily\\.", AccessServerMessageId.WebService_ConflictingOperationInProgress)
			},
			{
				50005,
				new ExceptionMapper("Sorry, the object couldn't be deleted because another user has modified it\\.", AccessServerMessageId.AccessSqlException_CustomError50005)
			},
			{
				50006,
				new ExceptionMapper("(.+) cannot be saved because someone else has made changes to it\\.", AccessServerMessageId.WebService_ObjectSaveConflict)
			},
			{
				50007,
				new ExceptionMapper("Object cannot be found\\.", AccessServerMessageId.WebService_ObjectNotFound)
			},
			{
				50008,
				new ExceptionMapper("The application contains one or more objects with an invalid definition\\. Verify that \\[(.+)\\] has a valid definition before proceeding\\.", AccessServerMessageId.ValidateApplicationException_InvalidUserObjectDefinition)
			},
			{
				50009,
				new ExceptionMapper("This app has been locked down by its developer so that no changes can be made\\. Sorry!", AccessServerMessageId.AccessSqlException_PermissionDenied)
			}
		};
	}

	private void InitializeSystemWarnings()
	{
		m_systemWarningNumbers = new HashSet<int>();
		m_systemWarningNumbers.Add(204);
		m_systemWarningNumbers.Add(565);
		m_systemWarningNumbers.Add(602);
		m_systemWarningNumbers.Add(603);
		m_systemWarningNumbers.Add(801);
		m_systemWarningNumbers.Add(845);
		m_systemWarningNumbers.Add(913);
		m_systemWarningNumbers.Add(929);
		m_systemWarningNumbers.Add(931);
		m_systemWarningNumbers.Add(932);
		m_systemWarningNumbers.Add(933);
		m_systemWarningNumbers.Add(934);
		m_systemWarningNumbers.Add(948);
		m_systemWarningNumbers.Add(972);
		m_systemWarningNumbers.Add(1121);
		m_systemWarningNumbers.Add(1204);
		m_systemWarningNumbers.Add(1214);
		m_systemWarningNumbers.Add(1220);
		m_systemWarningNumbers.Add(1221);
		m_systemWarningNumbers.Add(1510);
		m_systemWarningNumbers.Add(1511);
		m_systemWarningNumbers.Add(1522);
		m_systemWarningNumbers.Add(1532);
		m_systemWarningNumbers.Add(1533);
		m_systemWarningNumbers.Add(1803);
		m_systemWarningNumbers.Add(1807);
		m_systemWarningNumbers.Add(2809);
		m_systemWarningNumbers.Add(3456);
		m_systemWarningNumbers.Add(3625);
		m_systemWarningNumbers.Add(3627);
		m_systemWarningNumbers.Add(3628);
		m_systemWarningNumbers.Add(3807);
		m_systemWarningNumbers.Add(3904);
		m_systemWarningNumbers.Add(3966);
		m_systemWarningNumbers.Add(3967);
		m_systemWarningNumbers.Add(3999);
		m_systemWarningNumbers.Add(4014);
		m_systemWarningNumbers.Add(4408);
		m_systemWarningNumbers.Add(4895);
		m_systemWarningNumbers.Add(5534);
		m_systemWarningNumbers.Add(6559);
		m_systemWarningNumbers.Add(7836);
		m_systemWarningNumbers.Add(7884);
		m_systemWarningNumbers.Add(7885);
		m_systemWarningNumbers.Add(8504);
		m_systemWarningNumbers.Add(8268);
		m_systemWarningNumbers.Add(8634);
		m_systemWarningNumbers.Add(8642);
		m_systemWarningNumbers.Add(8645);
		m_systemWarningNumbers.Add(8646);
		m_systemWarningNumbers.Add(8648);
		m_systemWarningNumbers.Add(8649);
		m_systemWarningNumbers.Add(8651);
		m_systemWarningNumbers.Add(8657);
		m_systemWarningNumbers.Add(8966);
		m_systemWarningNumbers.Add(9002);
		m_systemWarningNumbers.Add(9003);
		m_systemWarningNumbers.Add(9004);
		m_systemWarningNumbers.Add(9014);
		m_systemWarningNumbers.Add(9015);
		m_systemWarningNumbers.Add(9016);
		m_systemWarningNumbers.Add(9100);
		m_systemWarningNumbers.Add(16906);
		m_systemWarningNumbers.Add(16999);
		m_systemWarningNumbers.Add(17886);
		m_systemWarningNumbers.Add(18056);
		m_systemWarningNumbers.Add(34101);
		m_systemWarningNumbers.Add(40188);
		m_systemWarningNumbers.Add(40604);
	}

	private void InitializeSystemErrors()
	{
		m_systemErrorNumbers = new HashSet<int>();
		m_systemErrorNumbers.Add(21);
		m_systemErrorNumbers.Add(211);
		m_systemErrorNumbers.Add(427);
		m_systemErrorNumbers.Add(605);
		m_systemErrorNumbers.Add(606);
		m_systemErrorNumbers.Add(615);
		m_systemErrorNumbers.Add(683);
		m_systemErrorNumbers.Add(684);
		m_systemErrorNumbers.Add(701);
		m_systemErrorNumbers.Add(802);
		m_systemErrorNumbers.Add(821);
		m_systemErrorNumbers.Add(822);
		m_systemErrorNumbers.Add(823);
		m_systemErrorNumbers.Add(824);
		m_systemErrorNumbers.Add(829);
		m_systemErrorNumbers.Add(832);
		m_systemErrorNumbers.Add(918);
		m_systemErrorNumbers.Add(1101);
		m_systemErrorNumbers.Add(1105);
		m_systemErrorNumbers.Add(1501);
		m_systemErrorNumbers.Add(1509);
		m_systemErrorNumbers.Add(1523);
		m_systemErrorNumbers.Add(3301);
		m_systemErrorNumbers.Add(3302);
		m_systemErrorNumbers.Add(3313);
		m_systemErrorNumbers.Add(3314);
		m_systemErrorNumbers.Add(3315);
		m_systemErrorNumbers.Add(3316);
		m_systemErrorNumbers.Add(3624);
		m_systemErrorNumbers.Add(3864);
		m_systemErrorNumbers.Add(7102);
		m_systemErrorNumbers.Add(7105);
		m_systemErrorNumbers.Add(7108);
		m_systemErrorNumbers.Add(7909);
		m_systemErrorNumbers.Add(8440);
		m_systemErrorNumbers.Add(8443);
		m_systemErrorNumbers.Add(8444);
		m_systemErrorNumbers.Add(8461);
		m_systemErrorNumbers.Add(8601);
		m_systemErrorNumbers.Add(8606);
		m_systemErrorNumbers.Add(8630);
		m_systemErrorNumbers.Add(8631);
		m_systemErrorNumbers.Add(8632);
		m_systemErrorNumbers.Add(9648);
		m_systemErrorNumbers.Add(9657);
		m_systemErrorNumbers.Add(17310);
		m_systemErrorNumbers.Add(17405);
		m_systemErrorNumbers.Add(18058);
		m_systemErrorNumbers.Add(25601);
	}

	internal AccessSqlExceptionMap(bool designTime)
		: this(designTime, isHighSeverity: false)
	{
	}

	internal AccessSqlExceptionMap(bool designTime, bool isHighSeverity)
	{
		DesignTime = designTime;
		m_isHighSeverity = isHighSeverity;
		InitializeSystemWarnings();
		InitializeSystemErrors();
		InitializeExceptionMap();
	}

	internal override AccessServerMessageId GetAccessExceptionId(int errorNumber, string errorMessage, out IList<string> parameters)
	{
		if (!TryLogNTEvent(errorNumber, errorMessage) && m_isHighSeverity)
		{
			ULS.SendTraceTag(4051526u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessSystemExceptionMap.GetAccessExceptionId : Access Services encountered an error on SQL Server: \nException:{0}", errorMessage);
		}
		AccessServerMessageId accessServerMessageId = AccessExceptionMap.LookupErrorIdFromDictionaryMap(m_exceptionMap, DesignTime, errorNumber, errorMessage, out parameters);
		if (errorNumber >= 50000 && accessServerMessageId == AccessServerMessageId.AccessSqlException_GenericError)
		{
			parameters = new List<string> { errorMessage };
			accessServerMessageId = AccessServerMessageId.AccessSqlException_ErrorMessage;
		}
		return accessServerMessageId;
	}

	private bool TryLogNTEvent(int errorNumber, string errorMessage)
	{
		if (m_systemWarningNumbers.Contains(errorNumber))
		{
			ULS.SendMappedEventTag(4051527u, ULSEvent.eventAccSrvSqlSystemExceptionMappedToWarning_s, errorMessage);
			return true;
		}
		if (m_systemErrorNumbers.Contains(errorNumber))
		{
			ULS.SendMappedEventTag(4051528u, ULSEvent.eventAccSrvSqlSystemExceptionMappedToError_s, errorMessage);
			return true;
		}
		return false;
	}
}

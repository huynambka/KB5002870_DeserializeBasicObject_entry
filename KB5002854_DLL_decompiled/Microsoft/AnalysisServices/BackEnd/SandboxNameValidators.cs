using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class SandboxNameValidators
{
	public const string MEASURE_INVALID_CHARACTERS_BACKCOMPAT = ".,;'`:/\\*|?\"&!+=[]{}<>";

	public const string COLUMN_OR_LEVEL_INVALID_CHARACTERS_BACKCOMPAT = ".,;'`:/\\*|?\"&%$!+=[]{}<>()";

	public const string MEASURE_INVALID_CHARACTERS = "";

	public const string COLUMN_OR_LEVEL_INVALID_CHARACTERS = "";

	public const string TABLE_INVALID_CHARACTERS = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";

	public const string PARTITION_INVALID_CHARACTERS = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";

	public const string ROLE_INVALID_CHARACTERS = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";

	public const string CUBE_INVALID_CHARACTERS = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";

	public const string DATABASE_INVALID_CHARACTERS = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";

	public const string PERSPECTIVE_INVALID_CHARACTERS = ".,;'`:/\\*|?\"&!+=[]{}<>";

	public const int MEASURE_MAXIMUM_LENGTH = 100;

	public const int COLUMN_OR_LEVEL_MAXIMUM_LENGTH = 100;

	public const int TABLE_NAME_MAXIMUM_LENGTH = 100;

	public const int PARTITION_NAME_MAXIMUM_LENGTH = 100;

	public const int ROLE_NAME_MAXIMUM_LENGTH = 100;

	public const int CUBE_NAME_MAXIMUM_LENGTH = 100;

	public const int DATABASE_NAME_MAXIMUM_LENGTH = 100;

	public const int PERSPECTIVE_MAXIMUM_LENGTH = 100;

	private DataModelingSandbox sandbox;

	internal SandboxNameValidators(DataModelingSandbox inputSandbox)
	{
		sandbox = inputSandbox;
	}

	public INameValidator MeasureName()
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		foreach (DataModelingTable table in sandbox.Tables)
		{
			nameValidatorImpl.AddExistingNames(table.Columns.GetAllExistingNames());
		}
		nameValidatorImpl.AddExistingNames(sandbox.Measures.GetAllExistingNames());
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = false;
		if (sandbox.ClientCompatLevel <= 200)
		{
			nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&!+=[]{}<>";
		}
		else
		{
			nameValidatorImpl.InvalidCharacters = "";
		}
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public INameValidator PerspectiveName()
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.AddExistingNames(sandbox.Perspectives);
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = true;
		nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&!+=[]{}<>";
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public INameValidator ColumnName(string tableName, string[] keywords)
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.AddExistingNames(sandbox.Tables[tableName].Columns.GetAllExistingNames());
		nameValidatorImpl.AddExistingNames(sandbox.Measures.GetAllExistingNames());
		nameValidatorImpl.AddExistingNames(keywords);
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = true;
		if (sandbox.ClientCompatLevel <= 200)
		{
			nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=[]{}<>()";
		}
		else
		{
			nameValidatorImpl.InvalidCharacters = "";
		}
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		nameValidatorImpl.SpacedDifferentiator = false;
		return nameValidatorImpl;
	}

	public INameValidator HierarchyName(string tableName)
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.AddExistingNames(sandbox.Tables[tableName].Columns.GetAllExistingNames());
		nameValidatorImpl.AddExistingNames(sandbox.Tables[tableName].Hierarchies.Select((DataModelingHierarchy hierarchy) => hierarchy.Name));
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = true;
		if (sandbox.ClientCompatLevel <= 200)
		{
			nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=[]{}<>()";
		}
		else
		{
			nameValidatorImpl.InvalidCharacters = "";
		}
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		nameValidatorImpl.SpacedDifferentiator = false;
		return nameValidatorImpl;
	}

	public INameValidator PartitionName()
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = true;
		nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public INameValidator RoleName(IEnumerable<string> existingNames)
	{
		NameValidatorImpl nameValidatorImpl = RoleName();
		nameValidatorImpl.AddExistingNames(existingNames);
		return nameValidatorImpl;
	}

	public NameValidatorImpl RoleName()
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = true;
		nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public INameValidator TableName()
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.AddExistingNames(sandbox.Tables.GetAllExistingNames());
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = true;
		nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public INameValidator CubeName()
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public INameValidator DatabaseName()
	{
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public INameValidator RelationshipRoleName(Relationship rel)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		NameValidatorImpl nameValidatorImpl = new NameValidatorImpl();
		List<string> list = new List<string>();
		foreach (DataModelingTable table in rel.FromColumn.Table.Sandbox.Tables)
		{
			foreach (Relationship item in (ModelComponentCollection)((DataModelingTableAmo)table).Dimension.Relationships)
			{
				Relationship val = item;
				list.Add(val.FromRelationshipEnd.Role);
				list.Add(val.ToRelationshipEnd.Role);
			}
		}
		nameValidatorImpl.AddExistingNames(list);
		nameValidatorImpl.AllowNamesToStartWithReservedPrefix = true;
		nameValidatorImpl.InvalidCharacters = ".,;'`:/\\*|?\"&%$!+=()[]{}<>";
		nameValidatorImpl.CaseSensitive = false;
		nameValidatorImpl.MaximumLength = 100;
		return nameValidatorImpl;
	}

	public static string EscapeSpecialCharacters(string name)
	{
		return EscapeCharacters(name, ']');
	}

	public static string EscapeCharacters(string name, char charToEscape)
	{
		return name.Replace(new string(charToEscape, 1), new string(charToEscape, 2));
	}

	public static string EscapeCharacters(string name, string stringToEscape)
	{
		return name.Replace(stringToEscape, stringToEscape + stringToEscape);
	}

	public static string RevertEscapedCharacters(string name, char charToEscape)
	{
		return name.Replace(new string(charToEscape, 2), new string(charToEscape, 1));
	}
}

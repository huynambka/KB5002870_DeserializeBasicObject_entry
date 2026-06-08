using System;
using System.Text;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class SyncChangeInfo
{
	private const string ObjectTypeToken = "ObjectType:";

	private const string ChangeTypeToken = "ChangeType:";

	private const string VersionToken = "Version:";

	private const string ObjectIdToken = "ObjectId:";

	public ConfigurationObjectType ObjectType { get; set; }

	public ChangeType ChangeType { get; set; }

	public PolicyVersion Version { get; set; }

	public Guid? ObjectId { get; set; }

	public SyncChangeInfo()
	{
	}

	public SyncChangeInfo(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			throw new ArgumentNullException("input");
		}
		string[] array = input.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = null;
			if (text.StartsWith("ObjectType:", StringComparison.OrdinalIgnoreCase))
			{
				if (text.Length <= "ObjectType:".Length)
				{
					throw new FormatException("ObjectType is null");
				}
				text2 = text.Substring("ObjectType:".Length, text.Length - "ObjectType:".Length);
				ObjectType = (ConfigurationObjectType)Enum.Parse(typeof(ConfigurationObjectType), text2);
			}
			else if (text.StartsWith("ChangeType:", StringComparison.OrdinalIgnoreCase))
			{
				if (text.Length <= "ChangeType:".Length)
				{
					throw new FormatException("ChangeType is null");
				}
				text2 = text.Substring("ChangeType:".Length, text.Length - "ChangeType:".Length);
				if (!Enum.TryParse<ChangeType>(text2, ignoreCase: true, out var result))
				{
					throw new FormatException("ChangeType is invalid");
				}
				ChangeType = result;
			}
			else if (text.StartsWith("Version:", StringComparison.OrdinalIgnoreCase))
			{
				if (text.Length <= "Version:".Length)
				{
					throw new FormatException("Version is null");
				}
				text2 = text.Substring("Version:".Length, text.Length - "Version:".Length);
				Version = PolicyVersion.Create(Guid.Parse(text2));
			}
			else
			{
				if (!text.StartsWith("ObjectId:", StringComparison.OrdinalIgnoreCase))
				{
					throw new FormatException("invalid token");
				}
				if (text.Length <= "ObjectId:".Length)
				{
					throw new FormatException("ObjectId is null");
				}
				text2 = text.Substring("ObjectId:".Length, text.Length - "ObjectId:".Length);
				ObjectId = Guid.Parse(text2);
			}
		}
	}

	public SyncChangeInfo(ConfigurationObjectType objectType)
		: this(objectType, ChangeType.Update, null, null)
	{
	}

	public SyncChangeInfo(ConfigurationObjectType objectType, ChangeType changeType)
		: this(objectType, changeType, null, null)
	{
	}

	public SyncChangeInfo(ConfigurationObjectType objectType, ChangeType changeType, PolicyVersion version)
		: this(objectType, changeType, version, null)
	{
	}

	public SyncChangeInfo(ConfigurationObjectType objectType, ChangeType changeType, PolicyVersion version, Guid? objectId)
	{
		ObjectType = objectType;
		ChangeType = changeType;
		Version = version;
		ObjectId = objectId;
	}

	public static SyncChangeInfo Parse(string input)
	{
		return new SyncChangeInfo(input);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ObjectType:");
		stringBuilder.Append(ObjectType.ToString());
		stringBuilder.Append(";");
		stringBuilder.Append("ChangeType:");
		stringBuilder.Append(ChangeType.ToString());
		stringBuilder.Append(";");
		if (Version != null)
		{
			stringBuilder.Append("Version:");
			stringBuilder.Append(Version.InternalStorage.ToString());
			stringBuilder.Append(";");
		}
		if (ObjectId.HasValue && ObjectId.HasValue)
		{
			stringBuilder.Append("ObjectId:");
			stringBuilder.Append(ObjectId.Value);
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}
}

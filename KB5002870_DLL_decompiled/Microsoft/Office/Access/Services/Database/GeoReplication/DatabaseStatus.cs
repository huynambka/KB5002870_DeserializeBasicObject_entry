using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class DatabaseStatus
{
	private static Regex originalDatabaseNameRegex = new Regex("^(?<dbname>db_[0-9a-f]{8}_[0-9a-f]{4}_[0-9a-f]{4}_[0-9a-f]{4}_[0-9a-f]{12}).*$", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled);

	private string _originalDatabaseName;

	public string DatabaseName { get; private set; }

	public string OriginalDatabaseName
	{
		get
		{
			if (_originalDatabaseName == null)
			{
				Match match = originalDatabaseNameRegex.Match(DatabaseName);
				if (match.Success)
				{
					_originalDatabaseName = match.Result("${dbname}");
				}
				else
				{
					_originalDatabaseName = DatabaseName;
				}
			}
			return _originalDatabaseName;
		}
	}

	public DateTime CreateDate { get; private set; }

	public DatabaseCopyStatus CopyStatus { get; private set; }

	public DatabaseStatus(string databaseName, DateTime createDate)
		: this(databaseName, createDate, null)
	{
	}

	public DatabaseStatus(string databaseName, DateTime createDate, DatabaseCopyStatus copyStatus)
	{
		DatabaseName = databaseName;
		CreateDate = createDate;
		CopyStatus = copyStatus;
	}

	public bool HasCopyRecord()
	{
		return CopyStatus != null;
	}

	public bool IsCopyValid()
	{
		if (HasCopyRecord())
		{
			return CopyStatus.IsCopyValid();
		}
		return false;
	}

	public bool IsCopyValid(TimeSpan catchupTimeout)
	{
		if (HasCopyRecord())
		{
			return CopyStatus.IsCopyValid(catchupTimeout);
		}
		return false;
	}

	public virtual bool IsCopyLinkConnected()
	{
		if (HasCopyRecord())
		{
			return CopyStatus.IsCopyLinkConnected();
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Database Name: {0}, Create Date: {1}", new object[2] { DatabaseName, CreateDate });
	}
}

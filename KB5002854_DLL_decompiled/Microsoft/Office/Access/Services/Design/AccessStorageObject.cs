using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

[DataContract]
public abstract class AccessStorageObject : AccessObject
{
	protected abstract string Folder { get; }

	protected abstract string FileExtension { get; }

	internal abstract string ContentType { get; }

	internal string FilePath
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(Folder);
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append('/');
			}
			stringBuilder.Append(base.Name);
			stringBuilder.Append(FileExtension);
			return stringBuilder.ToString();
		}
	}

	internal override string Definition
	{
		get
		{
			if (base.ProcessedDefinition == null && base.ProcessedContents != null)
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				base.ProcessedDefinition = uTF8Encoding.GetString(base.ProcessedContents);
			}
			return base.ProcessedDefinition;
		}
		set
		{
			base.ProcessedDefinition = value;
			base.ProcessedContents = null;
		}
	}

	internal override byte[] Contents
	{
		get
		{
			if (base.ProcessedContents == null && base.ProcessedDefinition != null)
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				base.ProcessedContents = uTF8Encoding.GetBytes(base.ProcessedDefinition);
			}
			return base.ProcessedContents;
		}
		set
		{
			base.ProcessedContents = value;
			base.ProcessedDefinition = null;
		}
	}

	protected internal AccessStorageObject(InternalType type)
		: base(type)
	{
	}

	internal override void Create()
	{
		ULS.SendTraceTag(267470u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessStorageObject.Create: Creating storage object {0} of type {1}.", base.Name, base.ObjectType);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectStorageInsert");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			InitializeStorageInsertParameters(secureSqlCommand);
			using (SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("ObjectStorageInsert"))
			{
				try
				{
					secureSqlCommand.Transaction = sqlTransaction;
					try
					{
						secureSqlCommand.ExecuteNonQueryLogged(scope);
					}
					catch (SqlException ex)
					{
						if (ex.Number == 2627)
						{
							throw new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
						}
						throw;
					}
					sqlTransaction.Commit();
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch
				{
					sqlTransaction.Rollback();
					throw;
				}
			}
			base.ID = (int)secureSqlCommand.Parameters["@id"].Value;
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		foreach (AccessObject childObject in base.ChildObjects)
		{
			childObject.ParentId = base.ID;
			childObject.Create();
		}
	}

	internal override void DatabaseFixUp(Application app)
	{
		if (base.ObjectType == AccessObjectType.Form)
		{
			string newDefinition = Regex.Replace(Definition, "Access\\.AccessApplication\\.LoadHTMLForm\\(\\\"/[^\\\"]*\\\"\\)", string.Concat("Access.AccessApplication.LoadHTMLForm(\"", app.ServerRelativeUrl, "\")"));
			Update(app, base.Description, newDefinition);
		}
	}

	protected void InitializeStorageInsertParameters(SecureSqlCommand command)
	{
		byte[] contents = Contents;
		InitializeObjectInsertParameters(command);
		command.Parameters.Add("@filePath", SqlDbType.NVarChar, 450).Value = FilePath;
		command.Parameters.Add("@contentType", SqlDbType.NVarChar, 50).Value = ContentType;
		command.Parameters.Add("@contents", SqlDbType.VarBinary, -1).Value = contents;
	}

	internal override void Rename(string newName)
	{
		ULS.SendTraceTag(820194u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessStorageObject.Rename: ID: '{0}'. Name: '{1}'. New Name: '{2}'.", base.ID, base.Name, newName);
		if (string.Equals(base.Name, newName, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(820195u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessStorageObject.Rename: No changes detected. Name: '{0}'.", base.Name);
			return;
		}
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
			secureSqlCommand.Transaction = sqlTransaction;
			string name = base.Name;
			try
			{
				base.Name = newName;
				InitializeUpdateCommand(secureSqlCommand);
				try
				{
					try
					{
						secureSqlCommand.ExecuteNonQueryLogged(commandScope);
					}
					catch (SqlException ex)
					{
						if (ex.Number == 2627)
						{
							throw new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
						}
						throw;
					}
					sqlTransaction.Commit();
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch (Exception ex3)
				{
					sqlTransaction.Rollback();
					ULS.SendExceptionTag(820224u, ULSCat.msoulscat_ACCSRV_Design, ex3, "Failed to apply T-SQL command(s): '{0}'. Transaction rolled back.", secureSqlCommand.CommandText);
					throw;
				}
			}
			catch
			{
				base.Name = name;
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
	}

	internal override void Update(string newDescription, XmlNode newDefinition)
	{
		Update(ContextScope.Current.Application, newDescription, newDefinition.OuterXml);
	}

	private void Update(Application app, string newDescription, string newDefinition)
	{
		ULS.SendTraceTag(267471u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessStorageObject.Update: Updating storage object {0} of type {1}.", base.Name, base.ObjectType);
		base.Description = newDescription;
		Definition = newDefinition;
		ApplicationCommandScope scope = app.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectStorageUpdate");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			InitializeStorageUpdateParameters(secureSqlCommand);
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("ObjectStorageUpdate");
			try
			{
				secureSqlCommand.Transaction = sqlTransaction;
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch
			{
				sqlTransaction.Rollback();
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
	}

	protected void InitializeStorageUpdateParameters(SecureSqlCommand command)
	{
		byte[] contents = Contents;
		InitializeObjectUpdateParameters(command);
		command.Parameters.Add("@filePath", SqlDbType.NVarChar, 450).Value = FilePath;
		command.Parameters.Add("@contents", SqlDbType.VarBinary, -1).Value = contents;
	}

	internal override void Delete()
	{
		ULS.SendTraceTag(267472u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessStorageObject.Delete: Deleting storage object {0} of type {1}.", base.Name, base.ObjectType);
		foreach (AccessObject childObject in base.ChildObjects)
		{
			childObject.Delete();
		}
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		using SecureSqlCommand command = commandScope.CreateCommand();
		InitializeDeleteCommand(command);
		command.ExecuteNonQueryLogged(commandScope);
	}
}

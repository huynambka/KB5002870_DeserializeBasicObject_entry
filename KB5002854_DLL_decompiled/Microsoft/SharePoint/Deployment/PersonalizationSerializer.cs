using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class PersonalizationSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		SPFile sPFile = obj as SPFile;
		SPImportSettings sPImportSettings = null;
		ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
		if (importStreamingContext != null)
		{
			sPImportSettings = importStreamingContext.Settings;
		}
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		if (!objectManager.ShouldImportAuthorEditorInfo())
		{
			return sPFile;
		}
		if (!sPFile.Exists)
		{
			sPImportSettings.Logger.Log(DeploymentLogSeverity.Error, new SPImportObject(sPFile.UniqueId, SPDeploymentObjectType.File, sPFile.ServerRelativeUrl), SPResource.GetString("FileNotFound"));
			return sPFile;
		}
		XmlElement personalizationData = (XmlElement)info.GetValue("Personalization", typeof(XmlElement));
		CreatePersonalization(objectManager, personalizationData, sPFile);
		return sPFile;
	}

	private void CreatePersonalization(ImportObjectManager objectManager, XmlElement personalizationData, SPFile file)
	{
		bool bIsGroup = false;
		int result = -1;
		if (!int.TryParse(personalizationData.GetAttribute("UserId"), NumberStyles.None, CultureInfo.InvariantCulture, out result))
		{
			return;
		}
		result = objectManager.ConvertToDestUserId(result, bAllowFallback: false, ref bIsGroup);
		if (result == -1 || bIsGroup)
		{
			return;
		}
		TransactionalSqlSession transactionalSqlSession = objectManager.Site.CreateTransactionalSession();
		using SqlCommand sqlCommand = GetCommandToCreatePersonalization();
		sqlCommand.Parameters["@SiteId"].Value = objectManager.Site.ID;
		sqlCommand.Parameters["@DocId"].Value = file.UniqueId;
		Guid targetId = objectManager.GetTargetId(new Guid(personalizationData.GetAttribute("WebPartId")));
		sqlCommand.Parameters["@WebPartId"].Value = targetId;
		sqlCommand.Parameters["@UserId"].Value = result;
		if (personalizationData.HasAttribute("WebPartOrder"))
		{
			sqlCommand.Parameters["@PartOrder"].Value = int.Parse(personalizationData.GetAttribute("WebPartOrder"), CultureInfo.InvariantCulture);
		}
		else
		{
			sqlCommand.Parameters["@PartOrder"].Value = DBNull.Value;
		}
		if (personalizationData.HasAttribute("WebPartZoneId"))
		{
			sqlCommand.Parameters["@ZoneId"].Value = personalizationData.GetAttribute("WebPartZoneId");
		}
		else
		{
			sqlCommand.Parameters["@ZoneId"].Value = DBNull.Value;
		}
		sqlCommand.Parameters["@IsIncluded"].Value = bool.Parse(personalizationData.GetAttribute("IsIncluded"));
		sqlCommand.Parameters["@FrameState"].Value = byte.Parse(personalizationData.GetAttribute("FrameState"), CultureInfo.InvariantCulture);
		sqlCommand.Parameters["@UserProperties"].Value = DBNull.Value;
		if (personalizationData.HasAttribute("UserProperties"))
		{
			sqlCommand.Parameters["@UserProperties"].Value = Convert.FromBase64String(personalizationData.GetAttribute("UserProperties"));
		}
		try
		{
			transactionalSqlSession.ExecuteNonQuery(sqlCommand);
			transactionalSqlSession.Commit();
		}
		finally
		{
			transactionalSqlSession.Dispose();
		}
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (context.Context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (obj is DataRow)
		{
			GetDataFromDataSet(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportStreamingContext exportStreamingContext = context.Context as ExportStreamingContext;
		_ = exportStreamingContext.Settings;
		ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
		DataRow dataRow = (DataRow)obj;
		info.AddValue("WebPartId", dataRow.ItemArray[0]);
		int num = (int)dataRow.ItemArray[2];
		info.AddValue("UserId", num);
		objectManager.AddUserGroupLookup(num, bIsGroup: false);
		if (!dataRow.IsNull(3))
		{
			info.AddValue("WebPartOrder", dataRow.ItemArray[3]);
		}
		if (!dataRow.IsNull(4))
		{
			info.AddValue("WebPartZoneId", dataRow.ItemArray[4]);
		}
		if (!dataRow.IsNull(5))
		{
			info.AddValue("IsIncluded", dataRow.ItemArray[5]);
		}
		if (!dataRow.IsNull(6))
		{
			info.AddValue("FrameState", dataRow.ItemArray[6]);
		}
		if (!dataRow.IsNull(7))
		{
			info.AddValue("UserProperties", dataRow.ItemArray[7]);
		}
	}

	private SqlCommand GetCommandToCreatePersonalization()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "proc_AddNonListViewFormPersonalization ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@WebPartId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@PartOrder", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@ZoneId", SqlDbType.NVarChar, 64));
		sqlCommand.Parameters.Add(new SqlParameter("@IsIncluded", SqlDbType.Bit));
		sqlCommand.Parameters.Add(new SqlParameter("@FrameState", SqlDbType.TinyInt));
		sqlCommand.Parameters.Add(new SqlParameter("@UserProperties", SqlDbType.VarBinary, -1));
		return sqlCommand;
	}
}

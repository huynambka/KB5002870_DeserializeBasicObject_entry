using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment;

internal class FileVersionEventSerializer : DeploymentSerializationSurrogate
{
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
		GetDataFromDataSet(obj, info, context);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		SPFile sPFile = obj as SPFile;
		if (sPFile == null)
		{
			SPListItem sPListItem = obj as SPListItem;
			object obj2 = sPListItem["FileRef"];
			sPFile = sPListItem.Web.GetFile(obj2.ToString());
		}
		InitializeImport(info, context.Context as ImportStreamingContext);
		try
		{
			int @int = info.GetInt32("UIVersion");
			int int2 = info.GetInt32("Type");
			DateTime dateTime = info.GetDateTime("Time");
			DateTime time = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
			SPUser user = base.ImportObjectManager.GetUser(base.InfoHelper, sPFile.Web, "UserId");
			if (user == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Failed to get user for file {0}.", new object[1] { sPFile.UniqueId });
				ULS.SendTraceTag(6149980u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				throw new SPException(text);
			}
			sPFile.VersionEvents.Add((SPFileVersionEventType)int2, @int, user.ID, time);
		}
		catch (Exception exception)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw;
			}
		}
		return null;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		DataRow dataRow = (DataRow)obj;
		info.AddValue("Id", dataRow.ItemArray[2]);
		info.AddValue("UIVersion", dataRow.ItemArray[1]);
		info.AddValue("Type", dataRow.ItemArray[3]);
		info.AddValue("Time", dataRow.ItemArray[4]);
		info.AddValue("UserId", dataRow.ItemArray[5]);
	}
}

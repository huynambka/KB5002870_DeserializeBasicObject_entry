using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001787 RID: 6023
	internal class FileVersionEventSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F9E5 RID: 63973 RVA: 0x0061F7A6 File Offset: 0x0061D9A6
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
			this.GetDataFromDataSet(obj, info, context);
		}

		// Token: 0x0600F9E6 RID: 63974 RVA: 0x0061F7D4 File Offset: 0x0061D9D4
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPFile spfile = obj as SPFile;
			if (spfile == null)
			{
				SPListItem splistItem = obj as SPListItem;
				object obj2 = splistItem["FileRef"];
				spfile = splistItem.Web.GetFile(obj2.ToString());
			}
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			try
			{
				int @int = info.GetInt32("UIVersion");
				int int2 = info.GetInt32("Type");
				DateTime dateTime = info.GetDateTime("Time");
				DateTime dateTime2 = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
				SPUser user = base.ImportObjectManager.GetUser(base.InfoHelper, spfile.Web, "UserId");
				if (user == null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Failed to get user for file {0}.", new object[] { spfile.UniqueId });
					ULS.SendTraceTag(6149980U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
					throw new SPException(text);
				}
				spfile.VersionEvents.Add((SPFileVersionEventType)int2, @int, user.ID, dateTime2);
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x0600F9E7 RID: 63975 RVA: 0x0061F914 File Offset: 0x0061DB14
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
}

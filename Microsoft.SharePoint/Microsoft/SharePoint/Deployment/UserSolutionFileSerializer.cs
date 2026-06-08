using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018A8 RID: 6312
	internal class UserSolutionFileSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FFCA RID: 65482 RVA: 0x0064A158 File Offset: 0x00648358
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			if (obj == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2369618U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2369619U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			XmlElement xmlElement = (XmlElement)info.GetValue("SolutionFile", typeof(XmlElement));
			string attribute = xmlElement.GetAttribute("ContentDataMappingName");
			string attribute2 = xmlElement.GetAttribute("SolutionFilePath");
			SPUserSolutionFileFlags spuserSolutionFileFlags = (SPUserSolutionFileFlags)Enum.Parse(typeof(SPUserSolutionFileFlags), xmlElement.GetAttribute("Flags"));
			string attribute3 = xmlElement.GetAttribute("LastModifiedTime");
			DateTime dateTime = DateTime.Parse(attribute3, CultureInfo.InvariantCulture);
			string attribute4 = xmlElement.GetAttribute("FeatureId");
			Guid? guid = null;
			if (!string.IsNullOrEmpty(attribute4))
			{
				guid = new Guid?(Guid.Parse(attribute4));
			}
			return new SolutionFileData(attribute, attribute2, spuserSolutionFileFlags, dateTime, guid);
		}

		// Token: 0x0600FFCB RID: 65483 RVA: 0x0064A254 File Offset: 0x00648454
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2369620U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2369621U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			this.GetDataFromObjectModel(obj, info, context);
		}

		// Token: 0x0600FFCC RID: 65484 RVA: 0x0064A2AC File Offset: 0x006484AC
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			SolutionFileData solutionFileData = obj as SolutionFileData;
			if (solutionFileData == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2369622U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2369623U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			info.AddValue("ContentDataMappingName", solutionFileData.ContentFileMapping);
			info.AddValue("SolutionFilePath", solutionFileData.SolutionFilePath);
			info.AddValue("Flags", solutionFileData.Flags);
			string text = solutionFileData.LastModifiedTime.ToString("o", CultureInfo.InvariantCulture);
			info.AddValue("LastModifiedTime", text);
			if (solutionFileData.FeatureId != null)
			{
				info.AddValue("FeatureId", solutionFileData.FeatureId);
			}
		}
	}
}

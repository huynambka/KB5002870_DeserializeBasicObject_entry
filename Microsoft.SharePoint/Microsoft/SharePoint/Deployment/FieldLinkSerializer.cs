using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001781 RID: 6017
	internal class FieldLinkSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F995 RID: 63893 RVA: 0x00619C8C File Offset: 0x00617E8C
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			SPFieldLink spfieldLink = obj as SPFieldLink;
			if (obj == null)
			{
				throw new InvalidOperationException();
			}
			info.AddValue("Name", spfieldLink.Name);
			info.AddValue("Required", spfieldLink.Required);
			info.AddValue("Hidden", spfieldLink.Hidden);
			info.AddValue("Default", spfieldLink.Default);
			info.AddValue("Customization", spfieldLink.Customization);
		}

		// Token: 0x0600F996 RID: 63894 RVA: 0x00619D0C File Offset: 0x00617F0C
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}
	}
}

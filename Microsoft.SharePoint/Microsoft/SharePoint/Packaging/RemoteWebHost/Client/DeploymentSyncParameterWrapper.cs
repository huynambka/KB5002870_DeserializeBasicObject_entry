using System;
using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CE5 RID: 3301
	internal class DeploymentSyncParameterWrapper
	{
		// Token: 0x17002A69 RID: 10857
		// (get) Token: 0x06008DAF RID: 36271 RVA: 0x003E19F2 File Offset: 0x003DFBF2
		private static Type Type
		{
			get
			{
				if (DeploymentSyncParameterWrapper._type == null)
				{
					DeploymentSyncParameterWrapper._type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentSyncParameter");
				}
				return DeploymentSyncParameterWrapper._type;
			}
		}

		// Token: 0x17002A6A RID: 10858
		// (get) Token: 0x06008DB0 RID: 36272 RVA: 0x003E1A24 File Offset: 0x003DFC24
		private static Type WellKnownTagType
		{
			get
			{
				if (DeploymentSyncParameterWrapper._wellKnownTagType == null)
				{
					DeploymentSyncParameterWrapper._wellKnownTagType = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentWellKnownTag");
				}
				return DeploymentSyncParameterWrapper._wellKnownTagType;
			}
		}

		// Token: 0x06008DB1 RID: 36273 RVA: 0x003E1A58 File Offset: 0x003DFC58
		public static bool HasWellKnownTag(object item, string flagName)
		{
			PropertyInfo property = DeploymentSyncParameterWrapper.Type.GetProperty("WellKnownTags");
			long num = (long)property.GetValue(item, null);
			long deploymentWellKnownTagValue = DeploymentSyncParameterWrapper.GetDeploymentWellKnownTagValue(flagName);
			return (num & deploymentWellKnownTagValue) == deploymentWellKnownTagValue;
		}

		// Token: 0x06008DB2 RID: 36274 RVA: 0x003E1A90 File Offset: 0x003DFC90
		public static void SetValue(object item, string value)
		{
			DeploymentSyncParameterWrapper.Type.GetProperty("Value", BindingFlags.Instance | BindingFlags.Public).SetValue(item, value, null);
		}

		// Token: 0x06008DB3 RID: 36275 RVA: 0x003E1AAC File Offset: 0x003DFCAC
		private static long GetDeploymentWellKnownTagValue(string enumName)
		{
			FieldInfo field = DeploymentSyncParameterWrapper.WellKnownTagType.GetField(enumName);
			return (long)field.GetRawConstantValue();
		}

		// Token: 0x04004F33 RID: 20275
		private static Type _type;

		// Token: 0x04004F34 RID: 20276
		private static Type _wellKnownTagType;
	}
}

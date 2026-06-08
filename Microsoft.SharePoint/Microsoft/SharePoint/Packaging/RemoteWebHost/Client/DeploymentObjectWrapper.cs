using System;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CE3 RID: 3299
	internal class DeploymentObjectWrapper : IDisposable
	{
		// Token: 0x06008DA3 RID: 36259 RVA: 0x003E178C File Offset: 0x003DF98C
		public DeploymentObjectWrapper(string provider, string path, object deploymentBaseOptions)
		{
			MethodInfo method = DeploymentObjectWrapper.DeploymentManagerType.GetMethod("CreateObject", new Type[]
			{
				typeof(string),
				typeof(string),
				DeploymentBaseOptionsWrapper.Type
			});
			this._deploymentObject = method.Invoke(null, BindingFlags.Static | BindingFlags.Public, null, new object[] { provider, path, deploymentBaseOptions }, CultureInfo.InvariantCulture);
		}

		// Token: 0x06008DA4 RID: 36260 RVA: 0x003E1804 File Offset: 0x003DFA04
		public DeploymentObjectWrapper(string provider, string path)
		{
			MethodInfo method = DeploymentObjectWrapper.DeploymentManagerType.GetMethod("CreateObject", new Type[]
			{
				typeof(string),
				typeof(string)
			});
			this._deploymentObject = method.Invoke(null, BindingFlags.Static | BindingFlags.Public, null, new object[] { provider, path }, CultureInfo.InvariantCulture);
		}

		// Token: 0x17002A64 RID: 10852
		// (get) Token: 0x06008DA5 RID: 36261 RVA: 0x003E186E File Offset: 0x003DFA6E
		public object DeploymentObject
		{
			get
			{
				return this._deploymentObject;
			}
		}

		// Token: 0x17002A65 RID: 10853
		// (get) Token: 0x06008DA6 RID: 36262 RVA: 0x003E1876 File Offset: 0x003DFA76
		public object SyncParameters
		{
			get
			{
				return DeploymentObjectWrapper.DeploymentObjectType.GetProperty("SyncParameters").GetValue(this._deploymentObject, null);
			}
		}

		// Token: 0x06008DA7 RID: 36263 RVA: 0x003E1894 File Offset: 0x003DFA94
		public void SyncTo(string provider, string path, object baseOptions, object syncOptions)
		{
			MethodInfo method = DeploymentObjectWrapper.DeploymentObjectType.GetMethod("SyncTo", new Type[]
			{
				typeof(string),
				typeof(string),
				DeploymentBaseOptionsWrapper.Type,
				DeploymentSyncOptionWrapper.Type
			});
			method.Invoke(this._deploymentObject, new object[] { provider, path, baseOptions, syncOptions });
		}

		// Token: 0x06008DA8 RID: 36264 RVA: 0x003E1909 File Offset: 0x003DFB09
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06008DA9 RID: 36265 RVA: 0x003E1918 File Offset: 0x003DFB18
		private void Dispose(bool disposing)
		{
			if (disposing && this._deploymentObject != null)
			{
				DeploymentObjectWrapper.DeploymentObjectType.GetMethod("Dispose").Invoke(this._deploymentObject, null);
				this._deploymentObject = null;
			}
		}

		// Token: 0x17002A66 RID: 10854
		// (get) Token: 0x06008DAA RID: 36266 RVA: 0x003E1948 File Offset: 0x003DFB48
		public static Type DeploymentManagerType
		{
			get
			{
				if (DeploymentObjectWrapper._deploymentManagerType == null)
				{
					DeploymentObjectWrapper._deploymentManagerType = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentManager");
				}
				return DeploymentObjectWrapper._deploymentManagerType;
			}
		}

		// Token: 0x17002A67 RID: 10855
		// (get) Token: 0x06008DAB RID: 36267 RVA: 0x003E197A File Offset: 0x003DFB7A
		public static Type DeploymentObjectType
		{
			get
			{
				if (DeploymentObjectWrapper._type == null)
				{
					DeploymentObjectWrapper._type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentObject");
				}
				return DeploymentObjectWrapper._type;
			}
		}

		// Token: 0x04004F2F RID: 20271
		private static Type _type;

		// Token: 0x04004F30 RID: 20272
		private object _deploymentObject;

		// Token: 0x04004F31 RID: 20273
		private static Type _deploymentManagerType;
	}
}

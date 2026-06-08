using System;
using System.IO;
using System.Reflection;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A55 RID: 2645
	internal class SetInitUserDiagnosticsManagerHandler : SPUnattendFarmCreationHandler
	{
		// Token: 0x17001F3C RID: 7996
		// (get) Token: 0x06006E4B RID: 28235 RVA: 0x0033941E File Offset: 0x0033761E
		public override string ExpectKey
		{
			get
			{
				return "SetInitUserDiagnosticsManager";
			}
		}

		// Token: 0x17001F3D RID: 7997
		// (get) Token: 0x06006E4C RID: 28236 RVA: 0x00339425 File Offset: 0x00337625
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06006E4D RID: 28237 RVA: 0x0033942C File Offset: 0x0033762C
		protected override void SPFarm_Created(object sender, SPFarmCreationEventArgs e)
		{
			if (e != null && e.Farm != null)
			{
				AssemblyName assemblyName = new AssemblyName("Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				Assembly assembly = Assembly.Load(assemblyName);
				if (assembly == null)
				{
					throw new FileNotFoundException("Microsoft.Online.SharePoint.Common");
				}
				Type type = assembly.GetType("Microsoft.Online.SharePoint.UserDiagnostics.UserDiagnosticsManager");
				if (type == null)
				{
					throw new SPException("UserDiagnosticsManager class doesn't exists.");
				}
				MethodInfo method = type.GetMethod("EnsureManager", BindingFlags.Static | BindingFlags.Public);
				if (method == null)
				{
					throw new SPException("No EnsureManager static method exists.");
				}
				method.Invoke(null, new object[] { e.Farm });
			}
		}
	}
}

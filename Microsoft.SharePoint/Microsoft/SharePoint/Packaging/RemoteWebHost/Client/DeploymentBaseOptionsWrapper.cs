using System;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CE2 RID: 3298
	internal class DeploymentBaseOptionsWrapper
	{
		// Token: 0x17002A5B RID: 10843
		// (get) Token: 0x06008D90 RID: 36240 RVA: 0x003E14F0 File Offset: 0x003DF6F0
		public static Type Type
		{
			get
			{
				if (DeploymentBaseOptionsWrapper._type == null)
				{
					DeploymentBaseOptionsWrapper._type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentBaseOptions");
				}
				return DeploymentBaseOptionsWrapper._type;
			}
		}

		// Token: 0x17002A5C RID: 10844
		// (get) Token: 0x06008D91 RID: 36241 RVA: 0x003E1522 File Offset: 0x003DF722
		public object DeploymentBaseOptions
		{
			get
			{
				return this._deploymentBaseOption;
			}
		}

		// Token: 0x06008D92 RID: 36242 RVA: 0x003E152A File Offset: 0x003DF72A
		public DeploymentBaseOptionsWrapper()
		{
			this._deploymentBaseOption = Activator.CreateInstance(DeploymentBaseOptionsWrapper.Type);
		}

		// Token: 0x06008D93 RID: 36243 RVA: 0x003E1544 File Offset: 0x003DF744
		public void SetTraceHandler(string eventHandlerMethodName, object eventHandlerClassInstance)
		{
			EventInfo @event = DeploymentBaseOptionsWrapper.Type.GetEvent("Trace");
			MethodInfo method = eventHandlerClassInstance.GetType().GetMethod(eventHandlerMethodName);
			Delegate @delegate = Delegate.CreateDelegate(@event.EventHandlerType, method);
			MethodInfo addMethod = @event.GetAddMethod();
			addMethod.Invoke(this._deploymentBaseOption, new object[] { @delegate });
		}

		// Token: 0x06008D94 RID: 36244 RVA: 0x003E159E File Offset: 0x003DF79E
		public static string GetTraceMessage(EventArgs e)
		{
			return (string)e.GetType().GetProperty("Message").GetValue(e, null);
		}

		// Token: 0x17002A5D RID: 10845
		// (get) Token: 0x06008D95 RID: 36245 RVA: 0x003E15BC File Offset: 0x003DF7BC
		// (set) Token: 0x06008D96 RID: 36246 RVA: 0x003E15DE File Offset: 0x003DF7DE
		public bool IncludeAclsProperty
		{
			get
			{
				return (bool)DeploymentBaseOptionsWrapper.Type.GetProperty("IncludeAcls").GetValue(this._deploymentBaseOption, null);
			}
			set
			{
				DeploymentBaseOptionsWrapper.Type.GetProperty("IncludeAcls").SetValue(this._deploymentBaseOption, value, null);
			}
		}

		// Token: 0x17002A5E RID: 10846
		// (get) Token: 0x06008D97 RID: 36247 RVA: 0x003E1601 File Offset: 0x003DF801
		// (set) Token: 0x06008D98 RID: 36248 RVA: 0x003E1623 File Offset: 0x003DF823
		public TraceLevel TraceLevelProperty
		{
			get
			{
				return (TraceLevel)DeploymentBaseOptionsWrapper.Type.GetProperty("TraceLevel").GetValue(this._deploymentBaseOption, null);
			}
			set
			{
				DeploymentBaseOptionsWrapper.Type.GetProperty("TraceLevel").SetValue(this._deploymentBaseOption, value, null);
			}
		}

		// Token: 0x17002A5F RID: 10847
		// (get) Token: 0x06008D99 RID: 36249 RVA: 0x003E1646 File Offset: 0x003DF846
		// (set) Token: 0x06008D9A RID: 36250 RVA: 0x003E1668 File Offset: 0x003DF868
		public string ComputerNameProperty
		{
			get
			{
				return (string)DeploymentBaseOptionsWrapper.Type.GetProperty("ComputerName").GetValue(this._deploymentBaseOption, null);
			}
			set
			{
				DeploymentBaseOptionsWrapper.Type.GetProperty("ComputerName").SetValue(this._deploymentBaseOption, value, null);
			}
		}

		// Token: 0x17002A60 RID: 10848
		// (get) Token: 0x06008D9B RID: 36251 RVA: 0x003E1686 File Offset: 0x003DF886
		// (set) Token: 0x06008D9C RID: 36252 RVA: 0x003E16A8 File Offset: 0x003DF8A8
		public string UserNameProperty
		{
			get
			{
				return (string)DeploymentBaseOptionsWrapper.Type.GetProperty("UserName").GetValue(this._deploymentBaseOption, null);
			}
			set
			{
				DeploymentBaseOptionsWrapper.Type.GetProperty("UserName").SetValue(this._deploymentBaseOption, value, null);
			}
		}

		// Token: 0x17002A61 RID: 10849
		// (get) Token: 0x06008D9D RID: 36253 RVA: 0x003E16C6 File Offset: 0x003DF8C6
		// (set) Token: 0x06008D9E RID: 36254 RVA: 0x003E16E8 File Offset: 0x003DF8E8
		public string PasswordProperty
		{
			get
			{
				return (string)DeploymentBaseOptionsWrapper.Type.GetProperty("Password").GetValue(this._deploymentBaseOption, null);
			}
			set
			{
				DeploymentBaseOptionsWrapper.Type.GetProperty("Password").SetValue(this._deploymentBaseOption, value, null);
			}
		}

		// Token: 0x17002A62 RID: 10850
		// (get) Token: 0x06008D9F RID: 36255 RVA: 0x003E1706 File Offset: 0x003DF906
		// (set) Token: 0x06008DA0 RID: 36256 RVA: 0x003E1728 File Offset: 0x003DF928
		public string AuthenticationTypeProperty
		{
			get
			{
				return (string)DeploymentBaseOptionsWrapper.Type.GetProperty("AuthenticationType").GetValue(this._deploymentBaseOption, null);
			}
			set
			{
				DeploymentBaseOptionsWrapper.Type.GetProperty("AuthenticationType").SetValue(this._deploymentBaseOption, value, null);
			}
		}

		// Token: 0x17002A63 RID: 10851
		// (get) Token: 0x06008DA1 RID: 36257 RVA: 0x003E1746 File Offset: 0x003DF946
		// (set) Token: 0x06008DA2 RID: 36258 RVA: 0x003E1768 File Offset: 0x003DF968
		public int RetryAttemptsProperty
		{
			get
			{
				return (int)DeploymentBaseOptionsWrapper.Type.GetProperty("RetryAttempts").GetValue(this._deploymentBaseOption, null);
			}
			set
			{
				DeploymentBaseOptionsWrapper.Type.GetProperty("RetryAttempts").SetValue(this._deploymentBaseOption, value, null);
			}
		}

		// Token: 0x04004F2D RID: 20269
		private object _deploymentBaseOption;

		// Token: 0x04004F2E RID: 20270
		private static Type _type;
	}
}

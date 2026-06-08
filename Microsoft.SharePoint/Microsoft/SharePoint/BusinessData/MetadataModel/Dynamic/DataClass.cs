using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x0200368A RID: 13962
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class DataClass : AccessControlledMetadataObject, IDataClass, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
	{
		// Token: 0x0602059A RID: 132506 RVA: 0x00B339A4 File Offset: 0x00B31BA4
		internal DataClass(string dataClassNamespace, string name, Version version, IDynamicMetadataProvider provider, IMetadataCatalog catalog, LobSystem lobSystem)
			: base(name, provider)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if (dataClassNamespace == null)
			{
				throw new ArgumentNullException("dataClassNamespace");
			}
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			if (dataClassNamespace.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MetadataObject" }), "dataClassNamespace");
			}
			if (dataClassNamespace.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MetadataObject" }), "dataClassNamespace");
			}
			this.version = version;
			this.catalog = catalog;
			this.lobSystem = lobSystem;
			this.dataClassNamespace = dataClassNamespace;
		}

		// Token: 0x1700A599 RID: 42393
		// (get) Token: 0x0602059B RID: 132507 RVA: 0x00B33A95 File Offset: 0x00B31C95
		public virtual string Namespace
		{
			get
			{
				return this.dataClassNamespace;
			}
		}

		// Token: 0x1700A59A RID: 42394
		// (get) Token: 0x0602059C RID: 132508 RVA: 0x00B33A9D File Offset: 0x00B31C9D
		public Version Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700A59B RID: 42395
		// (get) Token: 0x0602059D RID: 132509 RVA: 0x00B33AA5 File Offset: 0x00B31CA5
		public IMetadataCatalog Catalog
		{
			get
			{
				return this.catalog;
			}
		}

		// Token: 0x0602059E RID: 132510 RVA: 0x00B33AAD File Offset: 0x00B31CAD
		public ILobSystem GetLobSystem()
		{
			return this.lobSystem;
		}

		// Token: 0x0602059F RID: 132511 RVA: 0x00B33AB5 File Offset: 0x00B31CB5
		internal void SetLobSystem(LobSystem lobSystemInput)
		{
			this.lobSystem = lobSystemInput;
		}

		// Token: 0x060205A0 RID: 132512 RVA: 0x00B33ABE File Offset: 0x00B31CBE
		public virtual object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance)
		{
			return DataClassRuntime.Instance.Execute(this, methodInstanceToExecute, lobSystemInstance);
		}

		// Token: 0x060205A1 RID: 132513 RVA: 0x00B33ACD File Offset: 0x00B31CCD
		public virtual object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance, ref object[] overrideArgs)
		{
			return DataClassRuntime.Instance.Execute(this, methodInstanceToExecute, lobSystemInstance, ref overrideArgs);
		}

		// Token: 0x060205A2 RID: 132514 RVA: 0x00B33ADD File Offset: 0x00B31CDD
		public INamedMethodDictionary GetMethods()
		{
			if (this.methods == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.methods = base.DynamicMetadataProvider.GetMethods(this);
				}
				else
				{
					this.methods = new NamedMethodDictionary();
				}
			}
			return this.methods;
		}

		// Token: 0x060205A3 RID: 132515 RVA: 0x00B33B14 File Offset: 0x00B31D14
		public INamedMethodInstanceDictionary GetMethodInstances()
		{
			if (this.methodInstances == null)
			{
				NamedMethodInstanceDictionary namedMethodInstanceDictionary = new NamedMethodInstanceDictionary();
				foreach (IMethod method in this.GetMethods().Values)
				{
					INamedMethodInstanceDictionary namedMethodInstanceDictionary2 = method.GetMethodInstances();
					foreach (IMethodInstance methodInstance in namedMethodInstanceDictionary2.Values)
					{
						namedMethodInstanceDictionary.Set(methodInstance.Name, methodInstance);
					}
				}
				this.methodInstances = namedMethodInstanceDictionary;
			}
			return this.methodInstances;
		}

		// Token: 0x060205A4 RID: 132516 RVA: 0x00B33BD0 File Offset: 0x00B31DD0
		public IMethodInstance GetMethodInstance(string methodInstanceName, MethodInstanceType methodInstanceType)
		{
			if (methodInstanceName == null)
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			INamedMethodInstanceDictionary namedMethodInstanceDictionary = this.GetMethodInstances();
			foreach (IMethodInstance methodInstance in namedMethodInstanceDictionary.Values)
			{
				if (methodInstance.MethodInstanceType == methodInstanceType && methodInstance.Name.Equals(methodInstanceName))
				{
					return methodInstance;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByName"), new object[]
			{
				methodInstanceName,
				base.Name,
				this.Namespace,
				methodInstanceType.ToString()
			}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { methodInstanceName }), ExceptionHelper.Instance);
		}

		// Token: 0x060205A5 RID: 132517 RVA: 0x00B33CD4 File Offset: 0x00B31ED4
		public INamedMethodInstanceDictionary GetMethodInstances(MethodInstanceType methodInstanceType)
		{
			INamedMethodInstanceDictionary namedMethodInstanceDictionary = this.GetMethodInstances();
			NamedMethodInstanceDictionary namedMethodInstanceDictionary2 = new NamedMethodInstanceDictionary();
			foreach (IMethodInstance methodInstance in namedMethodInstanceDictionary.Values)
			{
				if (methodInstance.MethodInstanceType == methodInstanceType)
				{
					namedMethodInstanceDictionary2.Set(methodInstance.Name, methodInstance);
				}
			}
			return namedMethodInstanceDictionary2;
		}

		// Token: 0x060205A6 RID: 132518 RVA: 0x00B33D40 File Offset: 0x00B31F40
		public INamedActionDictionary GetActions()
		{
			if (this.actions == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.actions = base.DynamicMetadataProvider.GetActions(this);
				}
				else
				{
					this.actions = new NamedActionDictionary(3);
				}
			}
			return this.actions;
		}

		// Token: 0x060205A7 RID: 132519 RVA: 0x00B33D78 File Offset: 0x00B31F78
		public bool ContainsDefaultAction()
		{
			INamedPropertyDictionary properties = base.GetProperties();
			return properties.ContainsKey("DefaultAction") && properties["DefaultAction"] != null;
		}

		// Token: 0x060205A8 RID: 132520 RVA: 0x00B33DAC File Offset: 0x00B31FAC
		public IAction GetDefaultAction()
		{
			INamedPropertyDictionary properties = base.GetProperties();
			if (!properties.ContainsKey("DefaultAction"))
			{
				throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs1"));
			}
			string text;
			try
			{
				text = Convert.ToString(properties["DefaultAction"], CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException ex)
			{
				throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs2"), ex);
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			foreach (IAction action in this.GetActions().Values)
			{
				Action action2 = (Action)action;
				if (action2.Name == text)
				{
					return action2;
				}
			}
			throw new MetadataObjectNotFoundException(typeof(Action), "GetDefaultAction", ExceptionHelper.Instance);
		}

		// Token: 0x060205A9 RID: 132521 RVA: 0x00B33EA4 File Offset: 0x00B320A4
		internal void AddAction(Action action)
		{
			NamedActionDictionary namedActionDictionary = this.GetActions() as NamedActionDictionary;
			if (namedActionDictionary == null)
			{
				if (this.actions != null)
				{
					namedActionDictionary = new NamedActionDictionary(this.actions.Count);
					using (IEnumerator<KeyValuePair<string, IAction>> enumerator = this.actions.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, IAction> keyValuePair = enumerator.Current;
							namedActionDictionary.Set(keyValuePair.Key, keyValuePair.Value);
						}
						goto IL_006B;
					}
				}
				namedActionDictionary = new NamedActionDictionary();
				IL_006B:
				this.actions = namedActionDictionary;
			}
			if (!namedActionDictionary.ContainsKey(action.Name))
			{
				namedActionDictionary.Set(action.Name, action);
				return;
			}
			throw new DuplicateMetadataObjectException(namedActionDictionary[action.Name], "Name", ExceptionHelper.Instance);
		}

		// Token: 0x060205AA RID: 132522 RVA: 0x00B33F6C File Offset: 0x00B3216C
		protected virtual void AddMethod(Method method)
		{
			NamedMethodDictionary namedMethodDictionary = this.GetMethods() as NamedMethodDictionary;
			if (namedMethodDictionary == null)
			{
				if (this.methods != null)
				{
					namedMethodDictionary = new NamedMethodDictionary(this.methods.Count);
					using (IEnumerator<KeyValuePair<string, IMethod>> enumerator = this.methods.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, IMethod> keyValuePair = enumerator.Current;
							namedMethodDictionary.Set(keyValuePair.Key, keyValuePair.Value);
						}
						goto IL_006B;
					}
				}
				namedMethodDictionary = new NamedMethodDictionary();
				IL_006B:
				this.methods = namedMethodDictionary;
			}
			if (!namedMethodDictionary.ContainsKey(method.Name))
			{
				namedMethodDictionary.Set(method.Name, method);
				return;
			}
			throw new DuplicateMetadataObjectException(method, "Name", ExceptionHelper.Instance);
		}

		// Token: 0x0401A880 RID: 108672
		private string dataClassNamespace;

		// Token: 0x0401A881 RID: 108673
		private Version version;

		// Token: 0x0401A882 RID: 108674
		private LobSystem lobSystem;

		// Token: 0x0401A883 RID: 108675
		private IMetadataCatalog catalog;

		// Token: 0x0401A884 RID: 108676
		private NamedMethodDictionary methods;

		// Token: 0x0401A885 RID: 108677
		private NamedMethodInstanceDictionary methodInstances;

		// Token: 0x0401A886 RID: 108678
		private NamedActionDictionary actions;
	}
}

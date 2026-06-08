using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003703 RID: 14083
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class ExecutionContext : MarshalByRefObject, IExecutionContext, IDisposable, IExecutionContextInternal
	{
		// Token: 0x06020914 RID: 133396 RVA: 0x00B4DC44 File Offset: 0x00B4BE44
		internal ExecutionContext()
		{
			if (ExecutionContext.Current != null)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_ThereCanBeOnlyOne"));
			}
			ExecutionContext.Current = this;
			this.properties = new Dictionary<string, object>();
			this.manageList = new List<string>();
			this.executionList = new ReadOnlyCollection<IExecutionInfo>();
			this.preventExecution = false;
		}

		// Token: 0x06020915 RID: 133397 RVA: 0x00B4DCA4 File Offset: 0x00B4BEA4
		~ExecutionContext()
		{
			this.Dispose(false);
		}

		// Token: 0x1700A609 RID: 42505
		public object this[string propertyName]
		{
			get
			{
				return this.properties[propertyName];
			}
			set
			{
				this.properties[propertyName] = value;
			}
		}

		// Token: 0x06020918 RID: 133400 RVA: 0x00B4DCF1 File Offset: 0x00B4BEF1
		public bool IsPropertyDefined(string propertyName)
		{
			return this.properties.ContainsKey(propertyName);
		}

		// Token: 0x06020919 RID: 133401 RVA: 0x00B4DCFF File Offset: 0x00B4BEFF
		public bool UndefineProperty(string propertyName)
		{
			return this.properties.Remove(propertyName);
		}

		// Token: 0x1700A60A RID: 42506
		// (get) Token: 0x0602091A RID: 133402 RVA: 0x00B4DD0D File Offset: 0x00B4BF0D
		public Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IExecutionInfo> ExecutedMethods
		{
			get
			{
				return this.executionList;
			}
		}

		// Token: 0x0602091B RID: 133403 RVA: 0x00B4DD18 File Offset: 0x00B4BF18
		public bool IsManagedProperty(string propertyName)
		{
			if (!this.properties.ContainsKey(propertyName))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_PropertyNotDefined"), new object[] { propertyName }));
			}
			return this.manageList.Contains(propertyName);
		}

		// Token: 0x0602091C RID: 133404 RVA: 0x00B4DD6C File Offset: 0x00B4BF6C
		public void ManageProperty(string propertyName)
		{
			if (!this.properties.ContainsKey(propertyName))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_PropertyNotDefined"), new object[] { propertyName }));
			}
			if (!this.IsManagedProperty(propertyName))
			{
				this.manageList.Add(propertyName);
			}
		}

		// Token: 0x0602091D RID: 133405 RVA: 0x00B4DDC8 File Offset: 0x00B4BFC8
		public void UnManageProperty(string propertyName)
		{
			if (!this.properties.ContainsKey(propertyName))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_PropertyNotDefined"), new object[] { propertyName }));
			}
			if (this.IsManagedProperty(propertyName))
			{
				this.manageList.Remove(propertyName);
			}
		}

		// Token: 0x140000DD RID: 221
		// (add) Token: 0x0602091E RID: 133406 RVA: 0x00B4DE24 File Offset: 0x00B4C024
		// (remove) Token: 0x0602091F RID: 133407 RVA: 0x00B4DE5C File Offset: 0x00B4C05C
		public event ExecutionEventHandler MethodExecuted;

		// Token: 0x140000DE RID: 222
		// (add) Token: 0x06020920 RID: 133408 RVA: 0x00B4DE94 File Offset: 0x00B4C094
		// (remove) Token: 0x06020921 RID: 133409 RVA: 0x00B4DECC File Offset: 0x00B4C0CC
		public event ExecutionEventHandler MethodExecuting;

		// Token: 0x06020922 RID: 133410 RVA: 0x00B4DF01 File Offset: 0x00B4C101
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020923 RID: 133411 RVA: 0x00B4DF10 File Offset: 0x00B4C110
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				ExecutionContext.Current = null;
				foreach (string text in this.manageList)
				{
					object obj = this[text];
					IDisposable disposable = obj as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				foreach (IExecutionInfo executionInfo in this.executionList)
				{
					executionInfo.Dispose();
				}
				this.properties.Clear();
			}
		}

		// Token: 0x06020924 RID: 133412 RVA: 0x00B4DFCC File Offset: 0x00B4C1CC
		internal void AddExecutedMethod(IExecutionInfo info)
		{
			this.executionList.Add(info);
		}

		// Token: 0x06020925 RID: 133413 RVA: 0x00B4DFDA File Offset: 0x00B4C1DA
		internal bool RaiseMethodExecuting(IExecutionInfo info)
		{
			if (this.MethodExecuting != null)
			{
				this.MethodExecuting(this, info);
				return true;
			}
			return false;
		}

		// Token: 0x06020926 RID: 133414 RVA: 0x00B4DFF4 File Offset: 0x00B4C1F4
		internal bool RaiseMethodExecuted(IExecutionInfo info)
		{
			if (this.MethodExecuted != null)
			{
				this.MethodExecuted(this, info);
				return true;
			}
			return false;
		}

		// Token: 0x1700A60B RID: 42507
		// (get) Token: 0x06020927 RID: 133415 RVA: 0x00B4E00E File Offset: 0x00B4C20E
		// (set) Token: 0x06020928 RID: 133416 RVA: 0x00B4E016 File Offset: 0x00B4C216
		bool IExecutionContextInternal.PreventNextExecution
		{
			get
			{
				return this.preventExecution;
			}
			set
			{
				this.preventExecution = value;
			}
		}

		// Token: 0x1700A60C RID: 42508
		// (get) Token: 0x06020929 RID: 133417 RVA: 0x00B4E01F File Offset: 0x00B4C21F
		// (set) Token: 0x0602092A RID: 133418 RVA: 0x00B4E027 File Offset: 0x00B4C227
		IMethodInstance IExecutionContextInternal.FollowingMethodInstance
		{
			get
			{
				return this.nextMehtodInstance;
			}
			set
			{
				this.nextMehtodInstance = value;
			}
		}

		// Token: 0x0401A9B5 RID: 108981
		[ThreadStatic]
		internal static ExecutionContext Current;

		// Token: 0x0401A9B6 RID: 108982
		private IDictionary<string, object> properties;

		// Token: 0x0401A9B7 RID: 108983
		private IList<string> manageList;

		// Token: 0x0401A9B8 RID: 108984
		private ReadOnlyCollection<IExecutionInfo> executionList;

		// Token: 0x0401A9B9 RID: 108985
		private bool preventExecution;

		// Token: 0x0401A9BA RID: 108986
		private IMethodInstance nextMehtodInstance;
	}
}

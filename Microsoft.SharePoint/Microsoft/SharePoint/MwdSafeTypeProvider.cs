using System;
using System.Activities;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020011D1 RID: 4561
	internal class MwdSafeTypeProvider : IServerSafeTypeProvider, IDisposable
	{
		// Token: 0x0600B650 RID: 46672 RVA: 0x00492E39 File Offset: 0x00491039
		internal MwdSafeTypeProvider(SPWeb web)
		{
			this._spWeb = web;
		}

		// Token: 0x0600B651 RID: 46673 RVA: 0x00492E48 File Offset: 0x00491048
		void IDisposable.Dispose()
		{
			this._spWeb = null;
			if (this._whiteListActivities != null)
			{
				this._whiteListActivities.Clear();
				this._whiteListActivities = null;
			}
			if (this._blackListActivities != null)
			{
				this._blackListActivities.Clear();
				this._blackListActivities = null;
			}
		}

		// Token: 0x0600B652 RID: 46674 RVA: 0x00492E85 File Offset: 0x00491085
		bool IServerSafeTypeProvider.IsSafeType(Type type)
		{
			return this.IsSafeControl(type) || this.IsSafeActivity(type);
		}

		// Token: 0x0600B653 RID: 46675 RVA: 0x00492E9C File Offset: 0x0049109C
		private bool IsSafeControl(Type type)
		{
			if (type == null || !type.IsSubclassOf(typeof(Control)))
			{
				return false;
			}
			string text = null;
			return this._spWeb.SafeControls.IsSafeControl(this._spWeb.IsAppWeb, type, out text);
		}

		// Token: 0x0600B654 RID: 46676 RVA: 0x00492EE8 File Offset: 0x004910E8
		private static bool IsMTWType(Type referenceType)
		{
			if (referenceType == null || referenceType.IsAbstract || string.IsNullOrEmpty(referenceType.AssemblyQualifiedName))
			{
				return false;
			}
			List<string> list = new List<string> { "Microsoft.Activities.*, Microsoft.Activities, Version=1.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "Microsoft.ApplicationServer.*, Microsoft.Activities, Version=1.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" };
			bool flag = false;
			foreach (string text in list)
			{
				if (Regex.IsMatch(referenceType.AssemblyQualifiedName, text))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600B655 RID: 46677 RVA: 0x00492F84 File Offset: 0x00491184
		private bool IsSafeActivity(Type type)
		{
			if (type == null || !this.InitializeWorkflowTypes())
			{
				return false;
			}
			if (type.IsSubclassOf(this.WF4ActivityType) || type.IsSubclassOf(this.WF4ArgumentType) || MwdSafeTypeProvider.IsMTWType(type))
			{
				return true;
			}
			if (!type.IsSubclassOf(this.ActivityType))
			{
				return false;
			}
			if (this._whiteListActivities == null)
			{
				this._whiteListActivities = new Dictionary<string, List<Regex>>();
				this._blackListActivities = new Dictionary<string, List<Regex>>();
				IEnumerable authorizedTypesNoSite = SPWorkflowManager.GetAuthorizedTypesNoSite("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
				if (authorizedTypesNoSite != null)
				{
					foreach (object obj in authorizedTypesNoSite)
					{
						if (this.AuthorizedTypeType.IsAssignableFrom(obj.GetType()))
						{
							string text = this.AuthorizedTypeAuthorized.GetValue(obj, null) as string;
							string text2 = this.AuthorizedTypeAssembly.GetValue(obj, null) as string;
							Regex regex = this.AuthorizedTypeRegularExpression.GetValue(obj, null) as Regex;
							if (string.Compare(text, "true", StringComparison.OrdinalIgnoreCase) == 0)
							{
								List<Regex> list;
								if (this._whiteListActivities.ContainsKey(text2))
								{
									list = this._whiteListActivities[text2];
								}
								else
								{
									list = new List<Regex>();
									this._whiteListActivities[text2] = list;
								}
								list.Add(regex);
							}
							else
							{
								List<Regex> list2;
								if (this._blackListActivities.ContainsKey(text2))
								{
									list2 = this._blackListActivities[text2];
								}
								else
								{
									list2 = new List<Regex>();
									this._blackListActivities[text2] = list2;
								}
								list2.Add(regex);
							}
						}
					}
				}
			}
			bool flag = false;
			if (this._whiteListActivities.ContainsKey(type.Assembly.FullName))
			{
				List<Regex> list3 = this._whiteListActivities[type.Assembly.FullName];
				foreach (Regex regex2 in list3)
				{
					if (regex2.Match(type.AssemblyQualifiedName).Success)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			if (this._blackListActivities.ContainsKey(type.Assembly.FullName))
			{
				List<Regex> list4 = this._blackListActivities[type.Assembly.FullName];
				foreach (Regex regex3 in list4)
				{
					if (regex3.Match(type.AssemblyQualifiedName).Success)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600B656 RID: 46678 RVA: 0x00493240 File Offset: 0x00491440
		private bool InitializeWorkflowTypes()
		{
			if (!MwdSafeTypeProvider._initializedActivityTypes)
			{
				MwdSafeTypeProvider._initializedActivityTypes = true;
				try
				{
					this.InitializeWorkflowTypesInternal();
				}
				catch (FileLoadException)
				{
				}
				catch (FileNotFoundException)
				{
				}
			}
			return this.ActivityType != null && this.WF4ActivityType != null && this.WF4ArgumentType != null;
		}

		// Token: 0x0600B657 RID: 46679 RVA: 0x004932B0 File Offset: 0x004914B0
		private void InitializeWorkflowTypesInternal()
		{
			MwdSafeTypeProvider._wf4ActivityType = typeof(global::System.Activities.Activity);
			MwdSafeTypeProvider._wf4ArgumentType = typeof(Argument);
			MwdSafeTypeProvider._activityType = typeof(global::System.Workflow.ComponentModel.Activity);
			MwdSafeTypeProvider._authorizedTypeType = typeof(AuthorizedType);
			if (MwdSafeTypeProvider._authorizedTypeType != null)
			{
				MwdSafeTypeProvider._authorizedTypeAssembly = MwdSafeTypeProvider._authorizedTypeType.GetProperty("Assembly", BindingFlags.Instance | BindingFlags.Public);
				MwdSafeTypeProvider._authorizedTypeRegularExpression = MwdSafeTypeProvider._authorizedTypeType.GetProperty("RegularExpression", BindingFlags.Instance | BindingFlags.Public);
				MwdSafeTypeProvider._authorizedTypeAuthorized = MwdSafeTypeProvider._authorizedTypeType.GetProperty("Authorized", BindingFlags.Instance | BindingFlags.Public);
			}
		}

		// Token: 0x170036E7 RID: 14055
		// (get) Token: 0x0600B658 RID: 46680 RVA: 0x00493348 File Offset: 0x00491548
		private Type WF4ActivityType
		{
			get
			{
				return MwdSafeTypeProvider._wf4ActivityType;
			}
		}

		// Token: 0x170036E8 RID: 14056
		// (get) Token: 0x0600B659 RID: 46681 RVA: 0x0049334F File Offset: 0x0049154F
		private Type WF4ArgumentType
		{
			get
			{
				return MwdSafeTypeProvider._wf4ArgumentType;
			}
		}

		// Token: 0x170036E9 RID: 14057
		// (get) Token: 0x0600B65A RID: 46682 RVA: 0x00493356 File Offset: 0x00491556
		private Type ActivityType
		{
			get
			{
				return MwdSafeTypeProvider._activityType;
			}
		}

		// Token: 0x170036EA RID: 14058
		// (get) Token: 0x0600B65B RID: 46683 RVA: 0x0049335D File Offset: 0x0049155D
		private Type AuthorizedTypeType
		{
			get
			{
				return MwdSafeTypeProvider._authorizedTypeType;
			}
		}

		// Token: 0x170036EB RID: 14059
		// (get) Token: 0x0600B65C RID: 46684 RVA: 0x00493364 File Offset: 0x00491564
		private PropertyInfo AuthorizedTypeAssembly
		{
			get
			{
				return MwdSafeTypeProvider._authorizedTypeAssembly;
			}
		}

		// Token: 0x170036EC RID: 14060
		// (get) Token: 0x0600B65D RID: 46685 RVA: 0x0049336B File Offset: 0x0049156B
		private PropertyInfo AuthorizedTypeRegularExpression
		{
			get
			{
				return MwdSafeTypeProvider._authorizedTypeRegularExpression;
			}
		}

		// Token: 0x170036ED RID: 14061
		// (get) Token: 0x0600B65E RID: 46686 RVA: 0x00493372 File Offset: 0x00491572
		private PropertyInfo AuthorizedTypeAuthorized
		{
			get
			{
				return MwdSafeTypeProvider._authorizedTypeAuthorized;
			}
		}

		// Token: 0x04006B0B RID: 27403
		private SPWeb _spWeb;

		// Token: 0x04006B0C RID: 27404
		private Dictionary<string, List<Regex>> _whiteListActivities;

		// Token: 0x04006B0D RID: 27405
		private Dictionary<string, List<Regex>> _blackListActivities;

		// Token: 0x04006B0E RID: 27406
		private static bool _initializedActivityTypes;

		// Token: 0x04006B0F RID: 27407
		private static Type _wf4ActivityType;

		// Token: 0x04006B10 RID: 27408
		private static Type _wf4ArgumentType;

		// Token: 0x04006B11 RID: 27409
		private static Type _activityType;

		// Token: 0x04006B12 RID: 27410
		private static Type _authorizedTypeType;

		// Token: 0x04006B13 RID: 27411
		private static PropertyInfo _authorizedTypeAssembly;

		// Token: 0x04006B14 RID: 27412
		private static PropertyInfo _authorizedTypeRegularExpression;

		// Token: 0x04006B15 RID: 27413
		private static PropertyInfo _authorizedTypeAuthorized;
	}
}

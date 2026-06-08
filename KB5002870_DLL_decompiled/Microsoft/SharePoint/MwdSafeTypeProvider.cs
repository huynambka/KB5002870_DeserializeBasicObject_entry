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

namespace Microsoft.SharePoint;

internal class MwdSafeTypeProvider : IServerSafeTypeProvider, IDisposable
{
	private SPWeb _spWeb;

	private Dictionary<string, List<Regex>> _whiteListActivities;

	private Dictionary<string, List<Regex>> _blackListActivities;

	private static bool _initializedActivityTypes;

	private static Type _wf4ActivityType;

	private static Type _wf4ArgumentType;

	private static Type _activityType;

	private static Type _authorizedTypeType;

	private static PropertyInfo _authorizedTypeAssembly;

	private static PropertyInfo _authorizedTypeRegularExpression;

	private static PropertyInfo _authorizedTypeAuthorized;

	private Type WF4ActivityType => _wf4ActivityType;

	private Type WF4ArgumentType => _wf4ArgumentType;

	private Type ActivityType => _activityType;

	private Type AuthorizedTypeType => _authorizedTypeType;

	private PropertyInfo AuthorizedTypeAssembly => _authorizedTypeAssembly;

	private PropertyInfo AuthorizedTypeRegularExpression => _authorizedTypeRegularExpression;

	private PropertyInfo AuthorizedTypeAuthorized => _authorizedTypeAuthorized;

	internal MwdSafeTypeProvider(SPWeb web)
	{
		_spWeb = web;
	}

	void IDisposable.Dispose()
	{
		_spWeb = null;
		if (_whiteListActivities != null)
		{
			_whiteListActivities.Clear();
			_whiteListActivities = null;
		}
		if (_blackListActivities != null)
		{
			_blackListActivities.Clear();
			_blackListActivities = null;
		}
	}

	bool IServerSafeTypeProvider.IsSafeType(Type type)
	{
		if (!IsSafeControl(type))
		{
			return IsSafeActivity(type);
		}
		return true;
	}

	private bool IsSafeControl(Type type)
	{
		if (type == null || !type.IsSubclassOf(typeof(Control)))
		{
			return false;
		}
		string unsafeErrorMessage = null;
		return _spWeb.SafeControls.IsSafeControl(_spWeb.IsAppWeb, type, out unsafeErrorMessage);
	}

	private static bool IsMTWType(Type referenceType)
	{
		if (referenceType == null || referenceType.IsAbstract || string.IsNullOrEmpty(referenceType.AssemblyQualifiedName))
		{
			return false;
		}
		List<string> list = new List<string>();
		list.Add("Microsoft.Activities.*, Microsoft.Activities, Version=1.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
		list.Add("Microsoft.ApplicationServer.*, Microsoft.Activities, Version=1.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
		List<string> list2 = list;
		bool result = false;
		foreach (string item in list2)
		{
			if (Regex.IsMatch(referenceType.AssemblyQualifiedName, item))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool IsSafeActivity(Type type)
	{
		if (type == null || !InitializeWorkflowTypes())
		{
			return false;
		}
		if (type.IsSubclassOf(WF4ActivityType) || type.IsSubclassOf(WF4ArgumentType) || IsMTWType(type))
		{
			return true;
		}
		if (!type.IsSubclassOf(ActivityType))
		{
			return false;
		}
		if (_whiteListActivities == null)
		{
			_whiteListActivities = new Dictionary<string, List<Regex>>();
			_blackListActivities = new Dictionary<string, List<Regex>>();
			IEnumerable authorizedTypesNoSite = SPWorkflowManager.GetAuthorizedTypesNoSite("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
			if (authorizedTypesNoSite != null)
			{
				foreach (object item2 in authorizedTypesNoSite)
				{
					if (!AuthorizedTypeType.IsAssignableFrom(item2.GetType()))
					{
						continue;
					}
					string strA = AuthorizedTypeAuthorized.GetValue(item2, null) as string;
					string key = AuthorizedTypeAssembly.GetValue(item2, null) as string;
					Regex item = AuthorizedTypeRegularExpression.GetValue(item2, null) as Regex;
					if (string.Compare(strA, "true", StringComparison.OrdinalIgnoreCase) == 0)
					{
						List<Regex> list;
						if (_whiteListActivities.ContainsKey(key))
						{
							list = _whiteListActivities[key];
						}
						else
						{
							list = new List<Regex>();
							_whiteListActivities[key] = list;
						}
						list.Add(item);
					}
					else
					{
						List<Regex> list2;
						if (_blackListActivities.ContainsKey(key))
						{
							list2 = _blackListActivities[key];
						}
						else
						{
							list2 = new List<Regex>();
							_blackListActivities[key] = list2;
						}
						list2.Add(item);
					}
				}
			}
		}
		bool flag = false;
		if (_whiteListActivities.ContainsKey(type.Assembly.FullName))
		{
			List<Regex> list3 = _whiteListActivities[type.Assembly.FullName];
			foreach (Regex item3 in list3)
			{
				if (item3.Match(type.AssemblyQualifiedName).Success)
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
		if (_blackListActivities.ContainsKey(type.Assembly.FullName))
		{
			List<Regex> list4 = _blackListActivities[type.Assembly.FullName];
			foreach (Regex item4 in list4)
			{
				if (item4.Match(type.AssemblyQualifiedName).Success)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool InitializeWorkflowTypes()
	{
		if (!_initializedActivityTypes)
		{
			_initializedActivityTypes = true;
			try
			{
				InitializeWorkflowTypesInternal();
			}
			catch (FileLoadException)
			{
			}
			catch (FileNotFoundException)
			{
			}
		}
		if (ActivityType != null && WF4ActivityType != null)
		{
			return WF4ArgumentType != null;
		}
		return false;
	}

	private void InitializeWorkflowTypesInternal()
	{
		_wf4ActivityType = typeof(System.Activities.Activity);
		_wf4ArgumentType = typeof(Argument);
		_activityType = typeof(System.Workflow.ComponentModel.Activity);
		_authorizedTypeType = typeof(AuthorizedType);
		if (_authorizedTypeType != null)
		{
			_authorizedTypeAssembly = _authorizedTypeType.GetProperty("Assembly", BindingFlags.Instance | BindingFlags.Public);
			_authorizedTypeRegularExpression = _authorizedTypeType.GetProperty("RegularExpression", BindingFlags.Instance | BindingFlags.Public);
			_authorizedTypeAuthorized = _authorizedTypeType.GetProperty("Authorized", BindingFlags.Instance | BindingFlags.Public);
		}
	}
}

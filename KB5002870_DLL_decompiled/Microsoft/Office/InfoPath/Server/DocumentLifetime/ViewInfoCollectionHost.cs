using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class ViewInfoCollectionHost : ViewInfoCollection
{
	[Serializable]
	internal class ViewException : InfoPathLocalizedException
	{
		private string _viewName;

		public string ViewName => _viewName;

		public ViewException(InfoPathResourceManager.Ids messageId, string viewName)
			: base(messageId, viewName)
		{
			_viewName = viewName;
		}

		protected ViewException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			_viewName = info.GetString("_viewName");
		}

		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("_viewName", _viewName);
			base.GetObjectData(info, context);
		}
	}

	internal class ViewNotReadyException : ViewException
	{
		public ViewNotReadyException(string viewName)
			: base(InfoPathResourceManager.Ids.ViewSwitchViewNotReady, viewName)
		{
		}
	}

	internal class ViewInvalidNameException : ViewException
	{
		public ViewInvalidNameException(string viewName)
			: base(InfoPathResourceManager.Ids.ViewSwitchNoSuchView, viewName)
		{
		}
	}

	internal const string SwitchViewMethod = "SwitchView";

	private Document _mainDocument;

	private Dictionary<View, ViewInfo> _existingWrappers;

	public override int Count => _mainDocument.Solution.Views.Count;

	public override ViewInfo Initial
	{
		get
		{
			ViewInfo val = null;
			if (DocumentPIData.TryParse(_mainDocument.MainXml, out var piData) && piData != null && piData.TryGetValue(DocumentPIAttribute.InitialView, out var value) && value != null && _mainDocument.Solution.Views.TryGetValue(value, out var value2))
			{
				val = WrapView(value2);
			}
			if (val == null)
			{
				val = ((ViewInfoCollection)this).Default;
			}
			return val;
		}
		set
		{
			if (DocumentPIData.TryParse(_mainDocument.MainXml, out var piData) && piData != null)
			{
				piData.SetValue(DocumentPIAttribute.InitialView, value.Name);
				piData.Write(_mainDocument.MainXml);
			}
		}
	}

	public override ViewInfo this[int index]
	{
		get
		{
			ViewInfo viewInfo = null;
			OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, ViewsExceptionFilter, delegate
			{
				viewInfo = WrapView(_mainDocument.Solution.Views[index]);
			});
			return viewInfo;
		}
	}

	public override ViewInfo this[string viewName]
	{
		get
		{
			ViewInfo viewInfo = null;
			OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, ViewsExceptionFilter, delegate
			{
				viewInfo = WrapView(_mainDocument.Solution.Views[viewName]);
			});
			return viewInfo;
		}
	}

	public override ViewInfo Default
	{
		get
		{
			ViewInfo viewInfo = null;
			OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, ViewsExceptionFilter, delegate
			{
				viewInfo = WrapView(_mainDocument.DefaultView);
			});
			return viewInfo;
		}
	}

	internal ViewInfoCollectionHost(Document document)
	{
		_mainDocument = document;
		_existingWrappers = new Dictionary<View, ViewInfo>();
	}

	internal void SetDefaultViewInternal(ViewInfo viewInfo)
	{
		if (_mainDocument.Solution.Views.TryGetValue(viewInfo.Name, out var value))
		{
			_mainDocument.DefaultView = value;
		}
	}

	public override void SwitchView(string viewName)
	{
		OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, ViewsExceptionFilter, delegate
		{
			Views views = _mainDocument.Solution.Views;
			if (views.TryGetValue(viewName, out var value))
			{
				if (_mainDocument.CurrentView != null && !_mainDocument.ViewSwitched)
				{
					if (_mainDocument.CurrentView.Name != viewName)
					{
						_mainDocument.CurrentView = value;
						InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSVIEWSWITCHOM);
					}
					return;
				}
				throw new ViewNotReadyException(viewName);
			}
			throw new ViewInvalidNameException(viewName);
		});
	}

	public override void SwitchView(ViewInfo view)
	{
		((ViewInfoCollection)this).SwitchView(view.Name);
	}

	public override IEnumerator GetEnumerator()
	{
		int num = 0;
		ViewInfo[] array = (ViewInfo[])(object)new ViewInfo[_mainDocument.Solution.Views.Count];
		foreach (View value in _mainDocument.Solution.Views.Values)
		{
			array[num] = WrapView(value);
			num++;
		}
		return array.GetEnumerator();
	}

	internal ViewInfo WrapView(View view)
	{
		ViewInfo viewInfo = null;
		OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, ViewsExceptionFilter, delegate
		{
			if (!_existingWrappers.TryGetValue(view, out viewInfo))
			{
				viewInfo = (ViewInfo)(object)new ViewInfoHost(_mainDocument, view, this);
				_existingWrappers.Add(view, viewInfo);
			}
		});
		return viewInfo;
	}

	private static ExceptionFilterResult ViewsExceptionFilter(Exception e, out Exception newException)
	{
		if (e is ViewNotReadyException)
		{
			newException = OMExceptionManager.CreateInvalidOnLoadSwitchViewException();
			return ExceptionFilterResult.Converted;
		}
		if (e is ViewInvalidNameException)
		{
			newException = OMExceptionManager.CreateInvalidViewException((e as ViewException).ViewName);
			return ExceptionFilterResult.Converted;
		}
		return OMExceptionManager.DefaultExceptionFilter(e, out newException);
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server;

internal static class FormsServicePropertyMapper
{
	internal class FormsServicePropertyInfo
	{
		internal delegate string GetValueDelegate(FormsService formsService);

		internal delegate string SetValueDelegate(FormsService formsService, object newValue);

		internal enum PropertyValueType
		{
			StringValue,
			IntValue,
			BooleanValue
		}

		private string _name;

		private GetValueDelegate _getValue;

		private SetValueDelegate _setValue;

		private bool _createStsAdmCommandHandlerException;

		private PropertyValueType _valueType;

		internal string Name => _name;

		internal PropertyValueType ValueType => _valueType;

		internal bool ReadOnly => _setValue == null;

		internal bool CreateStsAdmCommandHandlerException => _createStsAdmCommandHandlerException;

		internal FormsServicePropertyInfo(string name, PropertyValueType valueType, GetValueDelegate getValue, SetValueDelegate setValue, bool createStsAdmCommandHandlerException)
		{
			_name = name;
			_getValue = getValue;
			_setValue = setValue;
			_valueType = valueType;
			_createStsAdmCommandHandlerException = createStsAdmCommandHandlerException;
		}

		public string GetValue(FormsService formsService)
		{
			return _getValue(formsService);
		}

		public string SetValue(FormsService formsService, object value)
		{
			return _setValue(formsService, value);
		}
	}

	internal static Dictionary<string, FormsServicePropertyInfo> Properties = CreateProperties();

	private static Dictionary<string, FormsServicePropertyInfo> CreateProperties()
	{
		Dictionary<string, FormsServicePropertyInfo> dictionary = new Dictionary<string, FormsServicePropertyInfo>(StringComparer.OrdinalIgnoreCase);
		FormsServicePropertyInfo formsServicePropertyInfo = new FormsServicePropertyInfo("DefaultDataConnectionTimeout", FormsServicePropertyInfo.PropertyValueType.IntValue, (FormsService formsService) => formsService.DefaultDataConnectionTimeout.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.DefaultDataConnectionTimeout = (int)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyDataDefaultConnectionTimeout);
		}, createStsAdmCommandHandlerException: false);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("MaxDataConnectionTimeout", FormsServicePropertyInfo.PropertyValueType.IntValue, (FormsService formsService) => formsService.MaxDataConnectionTimeout.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.MaxDataConnectionTimeout = (int)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyDataMaxConnectionTimeout);
		}, createStsAdmCommandHandlerException: false);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("MaxDataConnectionResponseSize", FormsServicePropertyInfo.PropertyValueType.IntValue, (FormsService formsService) => formsService.MaxDataConnectionResponseSize.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.MaxDataConnectionResponseSize = (int)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyDataMaxConnectionResponseSize);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("RequireSslForDataConnections", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.RequireSslForDataConnections.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.RequireSslForDataConnections = (bool)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyDataRequireSsl);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("AllowEmbeddedSqlForDataConnections", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.AllowEmbeddedSqlForDataConnections.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.AllowEmbeddedSqlForDataConnections = (bool)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyDataAllowEmbeddedSql);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("AllowUdcAuthenticationForDataConnections", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.AllowUdcAuthenticationForDataConnections.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.AllowUdcAuthenticationForDataConnections = (bool)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyDataAllowUdcAuth);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("AllowUserFormCrossDomainDataConnections", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.AllowUserFormCrossDomainDataConnections.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.AllowUserFormCrossDomainDataConnections = (bool)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyDataAllowIWCrossDomain);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("AllowUserFormBrowserEnabling", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.AllowUserFormBrowserEnabling.ToString(), delegate(FormsService formsService, object value)
		{
			bool flag = (bool)value;
			formsService.AllowUserFormBrowserEnabling = flag;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(flag ? InfoPathResourceManager.Ids.CommandLineSuccessEnableIWDeploy : InfoPathResourceManager.Ids.CommandLineSuccessDisableIWDeploy);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("AllowUserFormBrowserRendering", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.AllowUserFormBrowserRendering.ToString(), delegate(FormsService formsService, object value)
		{
			bool flag = (bool)value;
			formsService.AllowUserFormBrowserRendering = flag;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(flag ? InfoPathResourceManager.Ids.CommandLineSuccessEnableIWRender : InfoPathResourceManager.Ids.CommandLineSuccessDisableIWRender);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("AllowViewState", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.AllowViewState.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.AllowViewState = (bool)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyAllowViewStateSuccess);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("ViewStateThreshold", FormsServicePropertyInfo.PropertyValueType.IntValue, (FormsService formsService) => formsService.ViewStateThreshold.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.ViewStateThreshold = (int)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyViewStateThresholdSuccess);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("IgnoreRevocationUnknown", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.IgnoreRevocationFailure.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.IgnoreRevocationFailure = (bool)value;
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyIgnoreRevocationUnknownSuccess);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("AddRevocationUnknownCertificate", FormsServicePropertyInfo.PropertyValueType.StringValue, (FormsService formsService) => formsService.GetCertificate(disabled: true), delegate(FormsService formsService, object value)
		{
			formsService.SetCertificateDisabled((string)value, value: true);
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyAddRevocationUnknownCertificateSuccess);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("RemoveRevocationUnknownCertificate", FormsServicePropertyInfo.PropertyValueType.StringValue, (FormsService formsService) => formsService.GetCertificate(disabled: false), delegate(FormsService formsService, object value)
		{
			formsService.SetCertificateDisabled((string)value, value: false);
			((SPPersistedObject)formsService).Update();
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineSetFormsServicePropertyRemoveRevocationUnknownCertificateSuccess);
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		formsServicePropertyInfo = new FormsServicePropertyInfo("IgnoreExpirationFailure", FormsServicePropertyInfo.PropertyValueType.BooleanValue, (FormsService formsService) => formsService.IgnoreExpirationFailure.ToString(), delegate(FormsService formsService, object value)
		{
			formsService.IgnoreExpirationFailure = (bool)value;
			((SPPersistedObject)formsService).Update();
			return string.Empty;
		}, createStsAdmCommandHandlerException: true);
		dictionary[formsServicePropertyInfo.Name] = formsServicePropertyInfo;
		return dictionary;
	}
}

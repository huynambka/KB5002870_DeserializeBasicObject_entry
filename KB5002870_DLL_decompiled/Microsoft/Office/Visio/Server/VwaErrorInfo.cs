using System;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server;

[Serializable]
internal class VwaErrorInfo
{
	private string message;

	private string detail;

	private string shortMessage;

	private int fault;

	public int Fault
	{
		get
		{
			return fault;
		}
		set
		{
			fault = value;
		}
	}

	public string Message
	{
		get
		{
			if (message == null)
			{
				return string.Empty;
			}
			return message;
		}
		set
		{
			message = value;
		}
	}

	public string ShortMessage
	{
		get
		{
			if (shortMessage == null)
			{
				return string.Empty;
			}
			return shortMessage;
		}
		set
		{
			shortMessage = value;
		}
	}

	public string Detail
	{
		get
		{
			if (detail == null)
			{
				return string.Empty;
			}
			return detail;
		}
		set
		{
			detail = value;
		}
	}

	public static VwaErrorInfo Create(Exception error)
	{
		VwaErrorInfo vwaErrorInfo = new VwaErrorInfo();
		vwaErrorInfo.Message = string.Empty;
		vwaErrorInfo.Detail = string.Empty;
		vwaErrorInfo.ShortMessage = string.Empty;
		vwaErrorInfo.Fault = -1;
		if (HttpContext.Current != null && HttpContext.Current.IsDebuggingEnabled)
		{
			vwaErrorInfo.Detail = error.ToString();
		}
		if (error is FaultException<VisioGraphicsServiceFault> ex)
		{
			Microsoft.Office.Visio.Server.GraphicsServer.FaultCode error2 = ex.Detail.Error;
			error2 = (Microsoft.Office.Visio.Server.GraphicsServer.FaultCode)(vwaErrorInfo.Fault = (int)ConvertFaultCodeForO14Mode(error2));
			string resourceName = string.Format(CultureInfo.InvariantCulture, "Fault{0}", new object[1] { error2 });
			string resourceName2 = string.Format(CultureInfo.InvariantCulture, "Fault{0}Short", new object[1] { error2 });
			switch (error2)
			{
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.DataSourceConnectionError:
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.DataSourcePermissionError:
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.ExternalListConfigurationNotSupported:
			{
				string details = ex.Detail.Details;
				vwaErrorInfo.Message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(resourceName), new object[1] { details });
				vwaErrorInfo.ShortMessage = StringResourceManager.GetString(resourceName2);
				break;
			}
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.DataBindingConflict:
			{
				StringBuilder stringBuilder = new StringBuilder();
				DataBindingStates flags = (DataBindingStates)ex.Detail.Flags;
				if ((flags & DataBindingStates.PrimaryKeyColumnDeleted) != DataBindingStates.None)
				{
					stringBuilder.Append(StringResourceManager.GetString("ConflictPrimaryKeyColumnDeleted"));
					stringBuilder.Append(Environment.NewLine);
				}
				else if ((flags & DataBindingStates.ColumnDeleted) != DataBindingStates.None)
				{
					stringBuilder.Append(StringResourceManager.GetString("ConflictColumnDeleted"));
					stringBuilder.Append(Environment.NewLine);
				}
				else if ((flags & DataBindingStates.ColumnTypeChanged) != DataBindingStates.None)
				{
					stringBuilder.Append(StringResourceManager.GetString("ConflictColumnTypeChanged"));
					stringBuilder.Append(Environment.NewLine);
				}
				else if ((flags & DataBindingStates.RowDeleted) != DataBindingStates.None)
				{
					stringBuilder.Append(StringResourceManager.GetString("ConflictRowDeleted"));
					stringBuilder.Append(Environment.NewLine);
				}
				else if ((flags & DataBindingStates.RowDuplicated) != DataBindingStates.None)
				{
					stringBuilder.Append(StringResourceManager.GetString("ConflictRowDuplicated"));
					stringBuilder.Append(Environment.NewLine);
				}
				else
				{
					stringBuilder.Append(StringResourceManager.GetString("FaultDataBindingConflict"));
					stringBuilder.Append(Environment.NewLine);
				}
				vwaErrorInfo.Message = stringBuilder.ToString();
				vwaErrorInfo.ShortMessage = StringResourceManager.GetString(resourceName2);
				break;
			}
			default:
				vwaErrorInfo.Message = StringResourceManager.GetString(resourceName);
				if (string.IsNullOrEmpty(vwaErrorInfo.Message))
				{
					vwaErrorInfo.Message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("FaultGenericError"), new object[1] { (int)error2 });
					vwaErrorInfo.ShortMessage = StringResourceManager.GetString("FaultGenericErrorShort");
				}
				else
				{
					vwaErrorInfo.ShortMessage = StringResourceManager.GetString(resourceName2);
				}
				break;
			}
		}
		else if (error is AddonDataHandlerException)
		{
			vwaErrorInfo.Fault = 1;
			vwaErrorInfo.Message = error.Message;
		}
		else if (error is NullReferenceException)
		{
			vwaErrorInfo.Message = string.Empty;
		}
		else if (!(error is FaultException))
		{
			vwaErrorInfo.Message = error.Message;
		}
		if (string.IsNullOrEmpty(vwaErrorInfo.Message))
		{
			vwaErrorInfo.Message = StringResourceManager.GetString("InternalServerError");
			vwaErrorInfo.ShortMessage = StringResourceManager.GetString("InternalServerErrorShort");
		}
		return vwaErrorInfo;
	}

	public string ToXml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
		{
			xmlWriter.WriteStartElement("ErrorInfo");
			xmlWriter.WriteAttributeString("message", Message);
			xmlWriter.WriteAttributeString("detail", Detail);
			xmlWriter.WriteAttributeString("fault", Convert.ToString(Fault, CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("shortMessage", ShortMessage);
			xmlWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	private static Microsoft.Office.Visio.Server.GraphicsServer.FaultCode ConvertFaultCodeForO14Mode(Microsoft.Office.Visio.Server.GraphicsServer.FaultCode faultCode)
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			switch (faultCode)
			{
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.InvalidFileExtension:
				faultCode = Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.InvalidFileUrl;
				break;
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.VDWNotSupportExternalList:
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.ExternalListConfigurationNotSupported:
				faultCode = Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.OpenServerFileFailed;
				break;
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.IncompatibleDomain_15:
				faultCode = Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.IncompatibleDomain;
				break;
			case Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.ExcelFileNotInSharePoint:
				faultCode = Microsoft.Office.Visio.Server.GraphicsServer.FaultCode.DataProviderNotTrusted;
				break;
			}
		}
		return faultCode;
	}
}

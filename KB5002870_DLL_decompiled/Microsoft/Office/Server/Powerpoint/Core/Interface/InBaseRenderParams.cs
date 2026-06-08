using System;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public abstract class InBaseRenderParams
{
	private IServerCallBack m_serverCallBack;

	public IServerCallBack ServerCallBack
	{
		get
		{
			return m_serverCallBack;
		}
		set
		{
			if (value != null)
			{
				m_serverCallBack = value;
			}
		}
	}
}

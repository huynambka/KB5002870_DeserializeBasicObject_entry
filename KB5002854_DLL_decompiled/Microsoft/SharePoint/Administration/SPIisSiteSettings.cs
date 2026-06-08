using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisSiteSettings
{
	private enum MarshalIndex
	{
		Bindings,
		Handlers,
		Modules,
		UpdateOnly,
		Length
	}

	private List<SPIisBinding> m_Bindings;

	private List<SPIisHandler> m_Handlers;

	private List<SPIisModule> m_Modules;

	private bool m_UpdateOnly;

	public List<SPIisBinding> Bindings => m_Bindings;

	public List<SPIisHandler> Handlers => m_Handlers;

	public List<SPIisModule> Modules => m_Modules;

	internal bool UpdateOnly
	{
		get
		{
			return m_UpdateOnly;
		}
		set
		{
			m_UpdateOnly = value;
		}
	}

	public SPIisSiteSettings()
		: this(null)
	{
	}

	public SPIisSiteSettings(IEnumerable<SPIisBinding> bindings)
	{
		if (bindings == null)
		{
			m_Bindings = new List<SPIisBinding>();
		}
		else
		{
			m_Bindings = new List<SPIisBinding>(bindings);
		}
		m_Handlers = new List<SPIisHandler>();
		m_Modules = new List<SPIisModule>();
	}

	internal SPIisSiteSettings(object marshaledForAdminService)
	{
		if (marshaledForAdminService == null)
		{
			throw new ArgumentNullException("marshaledForAdminService");
		}
		object[] array = (object[])marshaledForAdminService;
		if (array == null || array.Length != 4)
		{
			throw new ArgumentOutOfRangeException("marshaledForAdminService");
		}
		List<SPIisBinding> list = new List<SPIisBinding>();
		List<object> list2 = (List<object>)array[0];
		if (list2 != null)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				list.Add(new SPIisBinding(list2[i]));
			}
		}
		m_Bindings = list;
		List<SPIisHandler> list3 = new List<SPIisHandler>();
		List<object> list4 = (List<object>)array[1];
		if (list4 != null)
		{
			for (int j = 0; j < list4.Count; j++)
			{
				list3.Add(new SPIisHandler(list4[j]));
			}
		}
		m_Handlers = list3;
		List<SPIisModule> list5 = new List<SPIisModule>();
		List<object> list6 = (List<object>)array[2];
		if (list6 != null)
		{
			for (int k = 0; k < list6.Count; k++)
			{
				list5.Add(new SPIisModule(list6[k]));
			}
		}
		m_Modules = list5;
		m_UpdateOnly = (bool)array[3];
	}

	internal static object MarshalForAdminService(SPIisSiteSettings toMarshal)
	{
		if (toMarshal == null)
		{
			return null;
		}
		object[] array = new object[4];
		List<object> list = null;
		if (toMarshal.m_Bindings != null)
		{
			list = new List<object>(toMarshal.m_Bindings.Count);
			foreach (SPIisBinding binding in toMarshal.m_Bindings)
			{
				if (binding != null)
				{
					list.Add(SPIisBinding.MarshalForAdminService(binding));
				}
			}
		}
		array[0] = list;
		List<object> list2 = null;
		if (toMarshal.m_Handlers != null)
		{
			list2 = new List<object>(toMarshal.m_Handlers.Count);
			foreach (SPIisHandler handler in toMarshal.m_Handlers)
			{
				if (handler != null)
				{
					list2.Add(SPIisHandler.MarshalForAdminService(handler));
				}
			}
		}
		array[1] = list2;
		List<object> list3 = null;
		if (toMarshal.m_Modules != null)
		{
			list3 = new List<object>(toMarshal.m_Modules.Count);
			foreach (SPIisModule module in toMarshal.m_Modules)
			{
				if (module != null)
				{
					list3.Add(SPIisModule.MarshalForAdminService(module));
				}
			}
		}
		array[2] = list3;
		array[3] = toMarshal.UpdateOnly;
		return array;
	}
}

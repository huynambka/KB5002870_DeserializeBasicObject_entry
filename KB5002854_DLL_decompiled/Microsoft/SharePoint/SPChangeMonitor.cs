using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Microsoft.SharePoint;

internal class SPChangeMonitor
{
	private ArrayList m_rgChanges = new ArrayList();

	private object m_objCur;

	internal void Attach(ref EventHandler<SPChangeEntry> evt)
	{
		evt = (EventHandler<SPChangeEntry>)Delegate.Combine(evt, new EventHandler<SPChangeEntry>(MonitorChange));
	}

	internal void Detach(ref EventHandler<SPChangeEntry> evt)
	{
		evt = (EventHandler<SPChangeEntry>)Delegate.Remove(evt, new EventHandler<SPChangeEntry>(MonitorChange));
	}

	internal void SaveXml(XmlWriter wtr)
	{
		wtr.WriteStartElement("Changes");
		for (int i = 0; i < m_rgChanges.Count; i++)
		{
			SPChangeEntry sPChangeEntry = m_rgChanges[i] as SPChangeEntry;
			sPChangeEntry.SaveXml(wtr);
		}
		wtr.WriteEndElement();
	}

	internal void LoadXml(XmlReader rdr)
	{
		rdr.MoveToContent();
		if (rdr.LocalName == "Changes")
		{
			rdr.Read();
		}
		while (rdr.LocalName == "Change")
		{
			SPChangeEntry sPChangeEntry = new SPChangeEntry();
			sPChangeEntry.LoadXml(rdr);
			m_rgChanges.Add(sPChangeEntry);
			if (!rdr.IsStartElement("Change"))
			{
				rdr.Read();
			}
		}
	}

	private void MonitorChange(object sender, SPChangeEntry ce)
	{
		switch (ce.Action)
		{
		case SPChangeAction.Update:
		case SPChangeAction.UpdateNoPush:
			ce.SetId(sender, sender, ref m_objCur);
			break;
		case SPChangeAction.Add:
			ce.SetId(sender, sender, ref m_objCur);
			break;
		case SPChangeAction.Delete:
			ce.SetId(sender, ce.DelValue, ref m_objCur);
			break;
		}
		m_rgChanges.Add(ce);
	}

	internal void ApplyChanges(object ct)
	{
		ApplyChangesCore(ct, applyAll: false, null, bFilterInclude: false);
	}

	internal void ApplyChangesCore(object ct, bool applyAll, Type typeFilter, bool bFilterInclude)
	{
		int count = m_rgChanges.Count;
		for (int i = 0; i < count; i++)
		{
			SPChangeEntry sPChangeEntry = m_rgChanges[i] as SPChangeEntry;
			MethodBase caller = sPChangeEntry.Caller;
			object[] array = null;
			if (typeFilter != null && typeFilter == caller.ReflectedType != bFilterInclude)
			{
				continue;
			}
			if (sPChangeEntry.Action == SPChangeAction.Update || sPChangeEntry.Action == SPChangeAction.UpdateNoPush)
			{
				object obj = SPCodeReader.GetObject(ct, caller.ReflectedType, sPChangeEntry.Path);
				if (obj == null)
				{
					if (sPChangeEntry.Path != null && sPChangeEntry.Path.Count > 0 && (m_objCur == null || m_objCur.GetType() != caller.ReflectedType))
					{
						break;
					}
					obj = m_objCur;
				}
				else
				{
					m_objCur = obj;
				}
				if (!applyAll && sPChangeEntry.Action != SPChangeAction.Update)
				{
					continue;
				}
				ParameterInfo[] parameters = caller.GetParameters();
				if (parameters.Length <= 1)
				{
					array = new object[1] { SPCodeReader.PropertyFromString(sPChangeEntry.Caller, sPChangeEntry.NewValue as string) };
				}
				else
				{
					if (parameters.Length != 2)
					{
						throw new ArgumentException();
					}
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sPChangeEntry.OldValue as string));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					object obj2 = SPCodeReader.CreateBlank(parameters[0].ParameterType);
					SPCodeReader.LoadChild(obj2, xmlTextReader);
					xmlTextReader.Close();
					XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(sPChangeEntry.NewValue as string));
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					object obj3 = SPCodeReader.CreateBlank(parameters[1].ParameterType);
					SPCodeReader.LoadChild(obj3, xmlTextReader2);
					xmlTextReader2.Close();
					array = new object[2] { obj2, obj3 };
				}
				caller.Invoke(obj, array);
			}
			else if (sPChangeEntry.Action == SPChangeAction.Delete)
			{
				if (caller.ReflectedType.GetInterface("ICollection") != null)
				{
					object obj4 = SPCodeReader.GetObject(ct, caller.ReflectedType, sPChangeEntry.Path.GetRange(1, sPChangeEntry.Path.Count - 1));
					if (obj4 == null)
					{
						obj4 = m_objCur;
					}
					else
					{
						m_objCur = obj4;
					}
					array = new object[1] { sPChangeEntry.Path[0] };
					caller.Invoke(obj4, array);
				}
			}
			else if (sPChangeEntry.Action == SPChangeAction.Add && caller.ReflectedType.GetInterface("ICollection") != null)
			{
				object obj5 = SPCodeReader.GetObject(ct, caller.ReflectedType, sPChangeEntry.Path);
				if (obj5 == null)
				{
					obj5 = m_objCur;
				}
				else
				{
					m_objCur = obj5;
				}
				XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(sPChangeEntry.NewValue as string));
				xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
				object obj6 = SPCodeReader.CreateBlank(caller.GetParameters()[0].ParameterType);
				SPCodeReader.LoadChild(obj6, xmlTextReader3);
				xmlTextReader3.Close();
				array = new object[1] { obj6 };
				caller.Invoke(obj5, array);
			}
		}
	}

	internal void Reset()
	{
		m_rgChanges = new ArrayList();
		m_objCur = null;
	}

	internal void ResetFiltered(Type typeFilter, bool bFilterInclude)
	{
		ArrayList rgChanges = m_rgChanges;
		Reset();
		if (!(typeFilter != null))
		{
			return;
		}
		int count = rgChanges.Count;
		for (int i = 0; i < count; i++)
		{
			SPChangeEntry sPChangeEntry = rgChanges[i] as SPChangeEntry;
			MethodBase caller = sPChangeEntry.Caller;
			if (typeFilter == caller.ReflectedType != bFilterInclude)
			{
				m_rgChanges.Add(sPChangeEntry);
			}
		}
	}
}

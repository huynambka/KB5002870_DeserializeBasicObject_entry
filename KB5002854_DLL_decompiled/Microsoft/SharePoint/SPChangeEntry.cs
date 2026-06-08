using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Xml;

namespace Microsoft.SharePoint;

internal class SPChangeEntry : EventArgs
{
	private SPChangeAction m_act;

	private object m_oldVal;

	private object m_newVal;

	private object m_delVal;

	private MethodBase m_caller;

	private ArrayList m_rgPath;

	public MethodBase Caller => m_caller;

	public SPChangeAction Action => m_act;

	public object OldValue => m_oldVal;

	public object NewValue => m_newVal;

	public object DelValue => m_delVal;

	public ArrayList Path => m_rgPath;

	public SPChangeEntry(SPChangeAction act, object oldValue, object newValue, MethodBase mb)
	{
		m_act = act;
		if (act == SPChangeAction.Delete)
		{
			m_delVal = oldValue;
		}
		if (oldValue != null)
		{
			if (oldValue is string)
			{
				m_oldVal = oldValue;
			}
			else
			{
				m_oldVal = SPCodeReader.SaveChild(oldValue);
			}
		}
		if (newValue != null)
		{
			if (newValue is string)
			{
				m_newVal = newValue;
			}
			else
			{
				m_newVal = SPCodeReader.SaveChild(newValue);
			}
		}
		if (mb == null)
		{
			StackFrame stackFrame = new StackFrame(1, fNeedFileInfo: false);
			m_caller = stackFrame.GetMethod();
		}
		else
		{
			m_caller = mb;
		}
	}

	internal SPChangeEntry()
	{
	}

	internal void LoadXml(XmlReader rdr)
	{
		rdr.MoveToContent();
		m_act = (SPChangeAction)Enum.Parse(typeof(SPChangeAction), rdr["type"]);
		m_caller = SPCodeReader.MethodFromString(rdr["method"]);
		if (m_act == SPChangeAction.Update)
		{
			rdr.Read();
			if (rdr.LocalName == "old")
			{
				m_oldVal = rdr.ReadInnerXml();
			}
			if (rdr.LocalName == "new")
			{
				m_newVal = rdr.ReadInnerXml();
			}
		}
		else if (m_act == SPChangeAction.Add)
		{
			m_oldVal = null;
			rdr.Read();
			if (rdr.LocalName == "new")
			{
				m_newVal = rdr.ReadInnerXml();
			}
		}
		else
		{
			rdr.Read();
		}
		if (rdr.NodeType != XmlNodeType.EndElement && rdr.LocalName == "path")
		{
			m_rgPath = new ArrayList();
			rdr.Read();
			while (rdr.LocalName == "id")
			{
				Type type = SPCodeReader.GetType(rdr["type"]);
				object value = SPCodeReader.ValueFromString(type, rdr["value"]);
				m_rgPath.Add(value);
				rdr.Read();
			}
			rdr.Read();
		}
	}

	internal void SaveXml(XmlWriter wtr)
	{
		wtr.WriteStartElement("Change");
		wtr.WriteAttributeString("type", Action.ToString("g"));
		if (Caller != null)
		{
			wtr.WriteAttributeString("method", SPCodeReader.StringFromMethod(Caller));
		}
		if (m_act != SPChangeAction.Delete)
		{
			if (OldValue != null)
			{
				wtr.WriteStartElement("old");
				wtr.WriteRaw(OldValue as string);
				wtr.WriteEndElement();
			}
			if (NewValue != null)
			{
				wtr.WriteStartElement("new");
				wtr.WriteRaw(NewValue as string);
				wtr.WriteEndElement();
			}
		}
		if (m_rgPath != null && m_rgPath.Count > 0)
		{
			wtr.WriteStartElement("path");
			foreach (object item in m_rgPath)
			{
				wtr.WriteStartElement("id");
				wtr.WriteAttributeString("value", item.ToString());
				wtr.WriteAttributeString("type", item.GetType().FullName);
				wtr.WriteEndElement();
			}
			wtr.WriteEndElement();
		}
		wtr.WriteEndElement();
	}

	internal void SetId(object sender, object o, ref object objCur)
	{
		if (sender == objCur && Action != SPChangeAction.Delete)
		{
			return;
		}
		if (Action == SPChangeAction.Delete)
		{
			object obj = SPCodeReader.GetId(o);
			if (obj == null)
			{
				obj = o;
			}
			if (m_rgPath == null)
			{
				m_rgPath = new ArrayList(3);
			}
			m_rgPath.Clear();
			m_rgPath.Add(obj);
			m_rgPath.AddRange(SPCodeReader.PathToRoot(sender));
		}
		else
		{
			m_rgPath = SPCodeReader.PathToRoot(o);
		}
		objCur = sender;
	}
}

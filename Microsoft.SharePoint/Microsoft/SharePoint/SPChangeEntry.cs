using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x02001559 RID: 5465
	internal class SPChangeEntry : EventArgs
	{
		// Token: 0x0600E002 RID: 57346 RVA: 0x0058898C File Offset: 0x00586B8C
		public SPChangeEntry(SPChangeAction act, object oldValue, object newValue, MethodBase mb)
		{
			this.m_act = act;
			if (act == SPChangeAction.Delete)
			{
				this.m_delVal = oldValue;
			}
			if (oldValue != null)
			{
				if (oldValue is string)
				{
					this.m_oldVal = oldValue;
				}
				else
				{
					this.m_oldVal = SPCodeReader.SaveChild(oldValue);
				}
			}
			if (newValue != null)
			{
				if (newValue is string)
				{
					this.m_newVal = newValue;
				}
				else
				{
					this.m_newVal = SPCodeReader.SaveChild(newValue);
				}
			}
			if (mb == null)
			{
				StackFrame stackFrame = new StackFrame(1, false);
				this.m_caller = stackFrame.GetMethod();
				return;
			}
			this.m_caller = mb;
		}

		// Token: 0x0600E003 RID: 57347 RVA: 0x00588A18 File Offset: 0x00586C18
		internal SPChangeEntry()
		{
		}

		// Token: 0x1700448B RID: 17547
		// (get) Token: 0x0600E004 RID: 57348 RVA: 0x00588A20 File Offset: 0x00586C20
		public MethodBase Caller
		{
			get
			{
				return this.m_caller;
			}
		}

		// Token: 0x1700448C RID: 17548
		// (get) Token: 0x0600E005 RID: 57349 RVA: 0x00588A28 File Offset: 0x00586C28
		public SPChangeAction Action
		{
			get
			{
				return this.m_act;
			}
		}

		// Token: 0x1700448D RID: 17549
		// (get) Token: 0x0600E006 RID: 57350 RVA: 0x00588A30 File Offset: 0x00586C30
		public object OldValue
		{
			get
			{
				return this.m_oldVal;
			}
		}

		// Token: 0x1700448E RID: 17550
		// (get) Token: 0x0600E007 RID: 57351 RVA: 0x00588A38 File Offset: 0x00586C38
		public object NewValue
		{
			get
			{
				return this.m_newVal;
			}
		}

		// Token: 0x1700448F RID: 17551
		// (get) Token: 0x0600E008 RID: 57352 RVA: 0x00588A40 File Offset: 0x00586C40
		public object DelValue
		{
			get
			{
				return this.m_delVal;
			}
		}

		// Token: 0x17004490 RID: 17552
		// (get) Token: 0x0600E009 RID: 57353 RVA: 0x00588A48 File Offset: 0x00586C48
		public ArrayList Path
		{
			get
			{
				return this.m_rgPath;
			}
		}

		// Token: 0x0600E00A RID: 57354 RVA: 0x00588A50 File Offset: 0x00586C50
		internal void LoadXml(XmlReader rdr)
		{
			rdr.MoveToContent();
			this.m_act = (SPChangeAction)Enum.Parse(typeof(SPChangeAction), rdr["type"]);
			this.m_caller = SPCodeReader.MethodFromString(rdr["method"]);
			if (this.m_act == SPChangeAction.Update)
			{
				rdr.Read();
				if (rdr.LocalName == "old")
				{
					this.m_oldVal = rdr.ReadInnerXml();
				}
				if (rdr.LocalName == "new")
				{
					this.m_newVal = rdr.ReadInnerXml();
				}
			}
			else if (this.m_act == SPChangeAction.Add)
			{
				this.m_oldVal = null;
				rdr.Read();
				if (rdr.LocalName == "new")
				{
					this.m_newVal = rdr.ReadInnerXml();
				}
			}
			else
			{
				rdr.Read();
			}
			if (rdr.NodeType != XmlNodeType.EndElement && rdr.LocalName == "path")
			{
				this.m_rgPath = new ArrayList();
				rdr.Read();
				while (rdr.LocalName == "id")
				{
					Type type = SPCodeReader.GetType(rdr["type"]);
					object obj = SPCodeReader.ValueFromString(type, rdr["value"]);
					this.m_rgPath.Add(obj);
					rdr.Read();
				}
				rdr.Read();
			}
		}

		// Token: 0x0600E00B RID: 57355 RVA: 0x00588BAC File Offset: 0x00586DAC
		internal void SaveXml(XmlWriter wtr)
		{
			wtr.WriteStartElement("Change");
			wtr.WriteAttributeString("type", this.Action.ToString("g"));
			if (this.Caller != null)
			{
				wtr.WriteAttributeString("method", SPCodeReader.StringFromMethod(this.Caller));
			}
			if (this.m_act != SPChangeAction.Delete)
			{
				if (this.OldValue != null)
				{
					wtr.WriteStartElement("old");
					wtr.WriteRaw(this.OldValue as string);
					wtr.WriteEndElement();
				}
				if (this.NewValue != null)
				{
					wtr.WriteStartElement("new");
					wtr.WriteRaw(this.NewValue as string);
					wtr.WriteEndElement();
				}
			}
			if (this.m_rgPath != null && this.m_rgPath.Count > 0)
			{
				wtr.WriteStartElement("path");
				foreach (object obj in this.m_rgPath)
				{
					wtr.WriteStartElement("id");
					wtr.WriteAttributeString("value", obj.ToString());
					wtr.WriteAttributeString("type", obj.GetType().FullName);
					wtr.WriteEndElement();
				}
				wtr.WriteEndElement();
			}
			wtr.WriteEndElement();
		}

		// Token: 0x0600E00C RID: 57356 RVA: 0x00588D10 File Offset: 0x00586F10
		internal void SetId(object sender, object o, ref object objCur)
		{
			if (sender == objCur && this.Action != SPChangeAction.Delete)
			{
				return;
			}
			if (this.Action == SPChangeAction.Delete)
			{
				object obj = SPCodeReader.GetId(o);
				if (obj == null)
				{
					obj = o;
				}
				if (this.m_rgPath == null)
				{
					this.m_rgPath = new ArrayList(3);
				}
				this.m_rgPath.Clear();
				this.m_rgPath.Add(obj);
				this.m_rgPath.AddRange(SPCodeReader.PathToRoot(sender));
			}
			else
			{
				this.m_rgPath = SPCodeReader.PathToRoot(o);
			}
			objCur = sender;
		}

		// Token: 0x04008CF6 RID: 36086
		private SPChangeAction m_act;

		// Token: 0x04008CF7 RID: 36087
		private object m_oldVal;

		// Token: 0x04008CF8 RID: 36088
		private object m_newVal;

		// Token: 0x04008CF9 RID: 36089
		private object m_delVal;

		// Token: 0x04008CFA RID: 36090
		private MethodBase m_caller;

		// Token: 0x04008CFB RID: 36091
		private ArrayList m_rgPath;
	}
}

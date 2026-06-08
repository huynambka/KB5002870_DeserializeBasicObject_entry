using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x02001561 RID: 5473
	internal class SPChangeMonitor
	{
		// Token: 0x0600E015 RID: 57365 RVA: 0x00588DE8 File Offset: 0x00586FE8
		internal void Attach(ref EventHandler<SPChangeEntry> evt)
		{
			evt = (EventHandler<SPChangeEntry>)Delegate.Combine(evt, new EventHandler<SPChangeEntry>(this.MonitorChange));
		}

		// Token: 0x0600E016 RID: 57366 RVA: 0x00588E04 File Offset: 0x00587004
		internal void Detach(ref EventHandler<SPChangeEntry> evt)
		{
			evt = (EventHandler<SPChangeEntry>)Delegate.Remove(evt, new EventHandler<SPChangeEntry>(this.MonitorChange));
		}

		// Token: 0x0600E017 RID: 57367 RVA: 0x00588E20 File Offset: 0x00587020
		internal void SaveXml(XmlWriter wtr)
		{
			wtr.WriteStartElement("Changes");
			for (int i = 0; i < this.m_rgChanges.Count; i++)
			{
				SPChangeEntry spchangeEntry = this.m_rgChanges[i] as SPChangeEntry;
				spchangeEntry.SaveXml(wtr);
			}
			wtr.WriteEndElement();
		}

		// Token: 0x0600E018 RID: 57368 RVA: 0x00588E70 File Offset: 0x00587070
		internal void LoadXml(XmlReader rdr)
		{
			rdr.MoveToContent();
			if (rdr.LocalName == "Changes")
			{
				rdr.Read();
			}
			while (rdr.LocalName == "Change")
			{
				SPChangeEntry spchangeEntry = new SPChangeEntry();
				spchangeEntry.LoadXml(rdr);
				this.m_rgChanges.Add(spchangeEntry);
				if (!rdr.IsStartElement("Change"))
				{
					rdr.Read();
				}
			}
		}

		// Token: 0x0600E019 RID: 57369 RVA: 0x00588EE0 File Offset: 0x005870E0
		private void MonitorChange(object sender, SPChangeEntry ce)
		{
			switch (ce.Action)
			{
			case SPChangeAction.Add:
				ce.SetId(sender, sender, ref this.m_objCur);
				break;
			case SPChangeAction.Delete:
				ce.SetId(sender, ce.DelValue, ref this.m_objCur);
				break;
			case SPChangeAction.Update:
			case SPChangeAction.UpdateNoPush:
				ce.SetId(sender, sender, ref this.m_objCur);
				break;
			}
			this.m_rgChanges.Add(ce);
		}

		// Token: 0x0600E01A RID: 57370 RVA: 0x00588F4C File Offset: 0x0058714C
		internal void ApplyChanges(object ct)
		{
			this.ApplyChangesCore(ct, false, null, false);
		}

		// Token: 0x0600E01B RID: 57371 RVA: 0x00588F58 File Offset: 0x00587158
		internal void ApplyChangesCore(object ct, bool applyAll, Type typeFilter, bool bFilterInclude)
		{
			int count = this.m_rgChanges.Count;
			for (int i = 0; i < count; i++)
			{
				SPChangeEntry spchangeEntry = this.m_rgChanges[i] as SPChangeEntry;
				MethodBase caller = spchangeEntry.Caller;
				if (!(typeFilter != null) || typeFilter == caller.ReflectedType == bFilterInclude)
				{
					if (spchangeEntry.Action == SPChangeAction.Update || spchangeEntry.Action == SPChangeAction.UpdateNoPush)
					{
						object obj = SPCodeReader.GetObject(ct, caller.ReflectedType, spchangeEntry.Path);
						if (obj == null)
						{
							if (spchangeEntry.Path != null && spchangeEntry.Path.Count > 0 && (this.m_objCur == null || this.m_objCur.GetType() != caller.ReflectedType))
							{
								return;
							}
							obj = this.m_objCur;
						}
						else
						{
							this.m_objCur = obj;
						}
						if (applyAll || spchangeEntry.Action == SPChangeAction.Update)
						{
							ParameterInfo[] parameters = caller.GetParameters();
							object[] array;
							if (parameters.Length <= 1)
							{
								array = new object[] { SPCodeReader.PropertyFromString(spchangeEntry.Caller, spchangeEntry.NewValue as string) };
							}
							else
							{
								if (parameters.Length != 2)
								{
									throw new ArgumentException();
								}
								XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(spchangeEntry.OldValue as string));
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								object obj2 = SPCodeReader.CreateBlank(parameters[0].ParameterType);
								SPCodeReader.LoadChild(obj2, xmlTextReader);
								xmlTextReader.Close();
								XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(spchangeEntry.NewValue as string));
								xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
								object obj3 = SPCodeReader.CreateBlank(parameters[1].ParameterType);
								SPCodeReader.LoadChild(obj3, xmlTextReader2);
								xmlTextReader2.Close();
								array = new object[] { obj2, obj3 };
							}
							caller.Invoke(obj, array);
						}
					}
					else if (spchangeEntry.Action == SPChangeAction.Delete)
					{
						if (caller.ReflectedType.GetInterface("ICollection") != null)
						{
							object obj4 = SPCodeReader.GetObject(ct, caller.ReflectedType, spchangeEntry.Path.GetRange(1, spchangeEntry.Path.Count - 1));
							if (obj4 == null)
							{
								obj4 = this.m_objCur;
							}
							else
							{
								this.m_objCur = obj4;
							}
							object[] array = new object[] { spchangeEntry.Path[0] };
							caller.Invoke(obj4, array);
						}
					}
					else if (spchangeEntry.Action == SPChangeAction.Add && caller.ReflectedType.GetInterface("ICollection") != null)
					{
						object obj5 = SPCodeReader.GetObject(ct, caller.ReflectedType, spchangeEntry.Path);
						if (obj5 == null)
						{
							obj5 = this.m_objCur;
						}
						else
						{
							this.m_objCur = obj5;
						}
						XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(spchangeEntry.NewValue as string));
						xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
						object obj6 = SPCodeReader.CreateBlank(caller.GetParameters()[0].ParameterType);
						SPCodeReader.LoadChild(obj6, xmlTextReader3);
						xmlTextReader3.Close();
						object[] array = new object[] { obj6 };
						caller.Invoke(obj5, array);
					}
				}
			}
		}

		// Token: 0x0600E01C RID: 57372 RVA: 0x00589272 File Offset: 0x00587472
		internal void Reset()
		{
			this.m_rgChanges = new ArrayList();
			this.m_objCur = null;
		}

		// Token: 0x0600E01D RID: 57373 RVA: 0x00589288 File Offset: 0x00587488
		internal void ResetFiltered(Type typeFilter, bool bFilterInclude)
		{
			ArrayList rgChanges = this.m_rgChanges;
			this.Reset();
			if (typeFilter != null)
			{
				int count = rgChanges.Count;
				for (int i = 0; i < count; i++)
				{
					SPChangeEntry spchangeEntry = rgChanges[i] as SPChangeEntry;
					MethodBase caller = spchangeEntry.Caller;
					if (typeFilter == caller.ReflectedType != bFilterInclude)
					{
						this.m_rgChanges.Add(spchangeEntry);
					}
				}
			}
		}

		// Token: 0x04008CFE RID: 36094
		private ArrayList m_rgChanges = new ArrayList();

		// Token: 0x04008CFF RID: 36095
		private object m_objCur;
	}
}

using System;
using System.Threading;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XmlEventInternal : XmlEventHostBase
{
	private XmlChangedEventHandler m_ChangingInternal;

	private XmlValidatingEventHandler m_Validating;

	private XmlChangedEventHandler m_Changed;

	public override bool RaiseUndoRedoForChanged
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public event XmlChangedEventHandler ChangingInternal
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			XmlChangedEventHandler val = this.m_ChangingInternal;
			XmlChangedEventHandler val2;
			do
			{
				val2 = val;
				XmlChangedEventHandler value2 = (XmlChangedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ChangingInternal, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			XmlChangedEventHandler val = this.m_ChangingInternal;
			XmlChangedEventHandler val2;
			do
			{
				val2 = val;
				XmlChangedEventHandler value2 = (XmlChangedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ChangingInternal, value2, val2);
			}
			while (val != val2);
		}
	}

	public override event XmlChangingEventHandler Changing
	{
		add
		{
			throw new NotImplementedException();
		}
		remove
		{
			throw new NotImplementedException();
		}
	}

	public override event XmlValidatingEventHandler Validating
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			XmlValidatingEventHandler val = this.m_Validating;
			XmlValidatingEventHandler val2;
			do
			{
				val2 = val;
				XmlValidatingEventHandler value2 = (XmlValidatingEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Validating, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			XmlValidatingEventHandler val = this.m_Validating;
			XmlValidatingEventHandler val2;
			do
			{
				val2 = val;
				XmlValidatingEventHandler value2 = (XmlValidatingEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Validating, value2, val2);
			}
			while (val != val2);
		}
	}

	public override event XmlChangedEventHandler Changed
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			XmlChangedEventHandler val = this.m_Changed;
			XmlChangedEventHandler val2;
			do
			{
				val2 = val;
				XmlChangedEventHandler value2 = (XmlChangedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Changed, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			XmlChangedEventHandler val = this.m_Changed;
			XmlChangedEventHandler val2;
			do
			{
				val2 = val;
				XmlChangedEventHandler value2 = (XmlChangedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Changed, value2, val2);
			}
			while (val != val2);
		}
	}

	internal XmlEventInternal()
	{
	}

	internal override void FireChangingEvent(XPathNavigator sender, XmlEventArgsHost args)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (this.ChangingInternal == null)
		{
			return;
		}
		Delegate[] invocationList = ((Delegate)(object)this.ChangingInternal).GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			XmlChangedEventHandler val = (XmlChangedEventHandler)invocationList[i];
			XmlEventArgsHost xmlEventArgsHost = args.Clone();
			val.Invoke((object)sender.Clone(), (XmlEventArgs)(object)xmlEventArgsHost);
			if (args is CancellableXmlEventArgsInternal cancellableXmlEventArgsInternal && ((CancellableXmlEventArgsInternal)xmlEventArgsHost).Cancel)
			{
				cancellableXmlEventArgsInternal.Cancel = true;
			}
		}
	}

	internal override void FireValidatingEvent(XPathNavigator sender, XmlValidatingEventArgsHost args, UserMessages userMessages)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (this.Validating != null)
		{
			Delegate[] invocationList = ((Delegate)(object)this.Validating).GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				XmlValidatingEventHandler val = (XmlValidatingEventHandler)invocationList[i];
				val.Invoke((object)sender.Clone(), (XmlValidatingEventArgs)(object)args.Clone());
			}
		}
	}

	internal override void FireChangedEvent(XPathNavigator sender, XmlEventArgsHost args, Document document)
	{
		if (this.Changed == null)
		{
			return;
		}
		int i = 0;
		Delegate[] invocationList = ((Delegate)(object)this.Changed).GetInvocationList();
		document.RunAndHandleExceptions(delegate
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			while (i < invocationList.Length)
			{
				XmlChangedEventHandler val = (XmlChangedEventHandler)invocationList[i++];
				val.Invoke((object)sender.Clone(), (XmlEventArgs)(object)args.Clone());
			}
		});
	}

	internal bool HasValidatingListeners()
	{
		Delegate[] array = null;
		if (this.Validating != null)
		{
			array = ((Delegate)(object)this.Validating).GetInvocationList();
		}
		if (array != null)
		{
			return array.Length > 0;
		}
		return false;
	}

	internal Delegate[] GetChangedEventSubscribers()
	{
		if (this.Changed != null)
		{
			return ((Delegate)(object)this.Changed).GetInvocationList();
		}
		return null;
	}
}

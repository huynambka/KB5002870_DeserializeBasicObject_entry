using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal abstract class ManagedContextBase : MandatoryDisposeObject, ICloneable
{
	[Serializable]
	internal class ContextAlreadySetException : InvalidOperationException
	{
		internal ContextAlreadySetException()
			: base("This context object has already been set on a thread.")
		{
		}
	}

	[Serializable]
	internal class ThreadAlreadyHasContextException : InvalidOperationException
	{
		internal ThreadAlreadyHasContextException()
			: base("Context already exists on thread when trying to set a new one.")
		{
		}
	}

	internal sealed class Auto : MandatoryDisposeObject
	{
		internal Auto(ManagedContextBase context)
		{
			SetContext(context);
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			ResetContext();
		}
	}

	private static LocalDataStoreSlot s_slot = Thread.AllocateDataSlot();

	private bool m_isSet;

	internal static ManagedContextBase Current
	{
		get
		{
			object data = Thread.GetData(s_slot);
			if (data == null)
			{
				return null;
			}
			if (!(data is ManagedContextBase result))
			{
				throw new InvalidOperationException("Wrong object type exists on the TLS where the ManagedContext should be.");
			}
			return result;
		}
	}

	protected internal bool IsSet
	{
		get
		{
			return m_isSet;
		}
		private set
		{
			m_isSet = value;
		}
	}

	internal ManagedContextBase()
	{
	}

	object ICloneable.Clone()
	{
		ULS.SendTraceTag(78610u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ManagedContextBase.Clone: Cloning Managed Context id = {0}.", base.DisposableObjectId);
		return Clone();
	}

	internal static ManagedContextBase SafeCloneCurrent()
	{
		ManagedContextBase result = null;
		if (Current != null)
		{
			result = Current.Clone();
		}
		return result;
	}

	internal static void SetContext(ManagedContextBase context)
	{
		if (context != null && context.IsSet)
		{
			throw new ContextAlreadySetException();
		}
		bool flag = false;
		try
		{
			object data = Thread.GetData(s_slot);
			if (data != null)
			{
				throw new ThreadAlreadyHasContextException();
			}
			Thread.SetData(s_slot, context);
			flag = true;
			if (context != null)
			{
				context.IsSet = true;
				context.OnSetContext();
				ULS.SendTraceTag(78612u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ManagedContextBase.SetContext: Set Managed Context with id = {0} on thread.", context.DisposableObjectId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78613u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ManagedContextBase.SetContext failed with error {0}", ex);
			if (flag)
			{
				Thread.SetData(s_slot, null);
			}
			throw;
		}
	}

	internal static void ResetContext()
	{
		ManagedContextBase dispose = Current;
		Thread.SetData(s_slot, null);
		if (dispose != null)
		{
			ULS.SendTraceTag(78614u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ManagedContextBase.ResetContext: Resetting Managed Context with id = {0}", dispose.DisposableObjectId);
			dispose.OnResetContext();
			HelperMethods.SafeDispose(ref dispose);
		}
	}

	internal abstract void PreprepareContext();

	internal abstract void OnSetContext();

	internal abstract void OnResetContext();

	internal abstract void ExecutionStarted();

	internal abstract void ExecutionEnded();

	internal abstract ManagedContextBase Clone();
}

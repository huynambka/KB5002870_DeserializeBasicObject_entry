using System;
using System.Reflection;

namespace Microsoft.Owin.Host.SystemWeb;

internal static class UnsafeIISMethods
{
	private class UnsafeIISMethodsWrapper
	{
		public Func<bool> CheckConfigChanged { get; private set; }

		public UnsafeIISMethodsWrapper()
		{
			Type type = Type.GetType("System.Web.Hosting.UnsafeIISMethods, System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
			if (type == null)
			{
				return;
			}
			MethodInfo method = type.GetMethod("MgdHasConfigChanged", BindingFlags.Static | BindingFlags.NonPublic);
			if (method == null)
			{
				return;
			}
			try
			{
				CheckConfigChanged = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), method);
			}
			catch (ArgumentException)
			{
			}
			catch (MissingMethodException)
			{
			}
			catch (MethodAccessException)
			{
			}
		}
	}

	private static readonly Lazy<UnsafeIISMethodsWrapper> IIS = new Lazy<UnsafeIISMethodsWrapper>(() => new UnsafeIISMethodsWrapper());

	public static bool RequestedAppDomainRestart
	{
		get
		{
			if (IIS.Value.CheckConfigChanged == null)
			{
				return false;
			}
			return !IIS.Value.CheckConfigChanged();
		}
	}

	public static bool CanDetectAppDomainRestart => IIS.Value.CheckConfigChanged != null;
}

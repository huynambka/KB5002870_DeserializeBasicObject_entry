using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProgressUpdateEventArgs : EventArgs
{
	private string m_feature;

	private uint m_numSteps;

	private uint m_currStep;

	private double m_percentage;

	internal string Feature => m_feature;

	internal uint TotalSteps => m_numSteps;

	internal uint CurrentStep => m_currStep;

	internal double Percentage => m_percentage;

	public SPProgressUpdateEventArgs(string feature, double percentage)
	{
		if (feature == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "feature"));
		}
		m_feature = feature;
		m_percentage = percentage;
	}

	public SPProgressUpdateEventArgs(string feature, uint numSteps, uint currentStep)
	{
		if (feature == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "feature"));
		}
		if (currentStep > numSteps)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The current step cannot be greater than the total number of steps"), string.Format(CultureInfo.InvariantCulture, "currentStep"));
		}
		m_feature = feature;
		m_numSteps = numSteps;
		m_currStep = currentStep;
	}
}

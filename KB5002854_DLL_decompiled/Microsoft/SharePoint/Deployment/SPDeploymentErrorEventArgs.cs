using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeploymentErrorEventArgs : EventArgs
{
	private SPDeploymentErrorType m_errorType;

	private SPDeploymentObject m_deployObject;

	private string m_errorMessage;

	private string m_recommendation;

	public SPDeploymentErrorType ErrorType => m_errorType;

	public SPDeploymentObject DeploymentObject => m_deployObject;

	public string ErrorMessage => m_errorMessage;

	public string Recommendation => m_recommendation;

	public SPDeploymentErrorEventArgs(SPDeploymentErrorType errorType, SPDeploymentObject deployObject, string errorMessage, string recommendation)
	{
		m_errorType = errorType;
		m_deployObject = deployObject;
		m_errorMessage = errorMessage;
		m_recommendation = recommendation;
	}
}

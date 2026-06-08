namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal static class P11FieldInfo
{
	internal static bool IsP11TaskEnterpriseCustomField(int pid)
	{
		return CustomFields.IsP11EnterpriseTaskCustomField(pid);
	}

	internal static bool IsP11ResourceEnterpriseCustomField(int pid)
	{
		return CustomFields.IsP11EnterpriseResourceCustomField(pid);
	}

	internal static bool IsP11ProjectEnterpriseCustomField(int pid)
	{
		pid = WinProjUtility.GetProjectPredefinedEnterpriseCustomField(pid);
		switch (pid)
		{
		case 188744529:
		case 188744530:
		case 188744531:
		case 188744532:
		case 188744533:
		case 188744534:
		case 188744535:
		case 188744536:
		case 188744537:
		case 188744538:
		case 188744539:
		case 188744540:
		case 188744541:
		case 188744542:
		case 188744543:
		case 188744544:
		case 188744545:
		case 188744546:
		case 188744547:
		case 188744548:
		case 188744549:
		case 188744550:
		case 188744551:
		case 188744552:
		case 188744553:
		case 188744554:
		case 188744555:
		case 188744556:
		case 188744557:
		case 188744558:
		case 188744559:
		case 188744560:
		case 188744561:
		case 188744562:
		case 188744563:
		case 188744564:
		case 188744565:
		case 188744566:
		case 188744567:
		case 188744568:
		case 188744569:
		case 188744570:
		case 188744571:
		case 188744572:
		case 188744573:
		case 188744574:
		case 188744575:
		case 188744576:
		case 188744577:
		case 188744578:
		case 188744589:
		case 188744590:
		case 188744591:
		case 188744592:
		case 188744593:
		case 188744594:
		case 188744595:
		case 188744596:
		case 188744597:
		case 188744598:
		case 188744599:
		case 188744600:
		case 188744601:
		case 188744602:
		case 188744603:
		case 188744604:
		case 188744605:
		case 188744606:
		case 188744607:
		case 188744608:
		case 188744609:
		case 188744610:
		case 188744611:
		case 188744612:
		case 188744613:
		case 188744614:
		case 188744615:
		case 188744616:
		case 188744617:
		case 188744618:
		case 188744649:
		case 188744650:
		case 188744651:
		case 188744652:
		case 188744653:
		case 188744654:
		case 188744655:
		case 188744656:
		case 188744657:
		case 188744658:
		case 188744659:
		case 188744660:
		case 188744661:
		case 188744662:
		case 188744663:
		case 188744664:
		case 188744665:
		case 188744666:
		case 188744667:
		case 188744668:
		case 188744689:
		case 188744690:
		case 188744691:
		case 188744692:
		case 188744693:
		case 188744694:
		case 188744695:
		case 188744696:
		case 188744697:
		case 188744698:
		case 188744699:
		case 188744700:
		case 188744701:
		case 188744702:
		case 188744703:
		case 188744704:
		case 188744705:
		case 188744706:
		case 188744707:
		case 188744708:
		case 188744709:
		case 188744710:
		case 188744711:
		case 188744712:
		case 188744713:
		case 188744714:
		case 188744715:
		case 188744716:
		case 188744717:
		case 188744718:
		case 188744719:
		case 188744720:
		case 188744721:
		case 188744722:
		case 188744723:
		case 188744724:
		case 188744725:
		case 188744726:
		case 188744727:
		case 188744728:
		case 188744729:
		case 188744730:
		case 188744731:
		case 188744732:
		case 188744733:
		case 188744734:
		case 188744735:
		case 188744736:
		case 188744737:
		case 188744738:
		case 188744739:
		case 188744740:
		case 188744741:
		case 188744742:
		case 188744743:
		case 188744744:
		case 188744745:
		case 188744746:
		case 188744747:
		case 188744748:
		case 188744749:
		case 188744750:
		case 188744751:
		case 188744752:
		case 188744753:
		case 188744754:
		case 188744755:
		case 188744756:
		case 188744757:
		case 188744758:
		case 188744759:
		case 188744760:
		case 188744761:
		case 188744762:
		case 188744763:
		case 188744764:
		case 188744765:
		case 188744766:
		case 188744767:
		case 188744768:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsP11AssignmentEnterpriseCustomField(int pid)
	{
		return CustomFields.IsP11EnterpriseAssignmentCustomField(pid);
	}

	internal static bool IsP11EnterpriseCustomField(ContainerID cntrId, int pid)
	{
		return cntrId switch
		{
			ContainerID.Assignment => IsP11AssignmentEnterpriseCustomField(pid), 
			ContainerID.Task => IsP11TaskEnterpriseCustomField(pid), 
			ContainerID.Resource => IsP11ResourceEnterpriseCustomField(pid), 
			ContainerID.Project => IsP11ProjectEnterpriseCustomField(pid), 
			_ => false, 
		};
	}

	internal static bool IsP11EnterpriseCustomField(int pid)
	{
		if (!IsP11AssignmentEnterpriseCustomField(pid) && !IsP11TaskEnterpriseCustomField(pid) && !IsP11ResourceEnterpriseCustomField(pid))
		{
			return IsP11ProjectEnterpriseCustomField(pid);
		}
		return true;
	}
}

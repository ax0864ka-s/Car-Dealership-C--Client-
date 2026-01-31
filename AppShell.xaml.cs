﻿using Informatics.FinancingDepartmentClient.Pages;

namespace Informatics.FinancingDepartmentClient
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //Set culture to en-US,
            //this is a temporary solution until (or rather, if) proper localization is implemented:
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo("en-US");
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo("en-US");

            //Register routes:
            Routing.RegisterRoute(nameof(CustomerDetailsPage), typeof(CustomerDetailsPage));
            Routing.RegisterRoute(nameof(CarDetailsPage), typeof(CarDetailsPage));
            Routing.RegisterRoute(nameof(FinanceAgreementDetailsPage), typeof(FinanceAgreementDetailsPage));
        }
    }
}
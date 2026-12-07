using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EJ2APIServices.Models;

namespace EJ2APIServices.Data
{
    /// <summary>
    /// In-memory sample data set for the POC. No database is used.
    /// Address is intentionally null/empty on some parties so the
    /// missing-field prompt flow (Requirement 1) can be demonstrated.
    /// </summary>
    public static class CaseRepository
    {
        private static readonly List<CaseData> _cases = new List<CaseData>
        {
            new CaseData
            {
                CaseNumber = "2026-CV-001234",
                CaseCaption = "Smith v. Johnson",
                Dates = CreateDatesData(),
                Parties = new List<PartyData>
                {
                    new PartyData { FirstName = "John", LastName = "Smith", Address = "New York", PartyAttorneys = new List<PartyAttorneyData>
                    {
                        new PartyAttorneyData { FirstName = "Olivia", LastName = "Bennett", Address = "14 West 32nd Street, New York" },
                        new PartyAttorneyData { FirstName = "Marcus", LastName = "Chen", Address = "82 Madison Avenue, New York" },
                        new PartyAttorneyData { FirstName = "Priya", LastName = "Shah", Address = "305 Hudson Street, New York" },
                        new PartyAttorneyData { FirstName = "Ethan", LastName = "Brooks", Address = "19 East 45th Street, New York" }
                    }},
                    new PartyData { FirstName = "Emily", LastName = "Johnson", Address = null, PartyAttorneys = new List<PartyAttorneyData>
                    {
                        new PartyAttorneyData { FirstName = "Sofia", LastName = "Rivera", Address = "266 Broadway, Brooklyn" },
                        new PartyAttorneyData { FirstName = "Daniel", LastName = "Foster", Address = "731 Lexington Avenue, New York" },
                        new PartyAttorneyData { FirstName = "Ava", LastName = "Patel", Address = "48 Court Street, Brooklyn" },
                        new PartyAttorneyData { FirstName = "Noah", LastName = "Kim", Address = "120 Fifth Avenue, New York" }
                    }}
                },
                CurrentUser = new CurrentUserData
                {
                    CurrentFirstName = "John",
                    CurrentLastName = "Doe",
                    CurrentEmail = "john.doe@example.com"
                }
            },
            new CaseData
            {
                CaseNumber = "2026-CV-001237",
                CaseCaption = "Smith v. Anderson",
                Dates = CreateDatesData(),
                Parties = new List<PartyData>
                {
                    new PartyData { FirstName = "Michael", LastName = "Smith", Address = "Chicago", PartyAttorneys = new List<PartyAttorneyData>
                    {
                        new PartyAttorneyData { FirstName = "Grace", LastName = "Turner", Address = "210 North Clark Street, Chicago" },
                        new PartyAttorneyData { FirstName = "Julian", LastName = "Morales", Address = "55 West Monroe Street, Chicago" },
                        new PartyAttorneyData { FirstName = "Maya", LastName = "Desai", Address = "830 South Michigan Avenue, Chicago" },
                        new PartyAttorneyData { FirstName = "Caleb", LastName = "Reed", Address = "17 East Madison Street, Chicago" }
                    }},
                    new PartyData { FirstName = "Sarah", LastName = "Anderson", Address = null, PartyAttorneys = new List<PartyAttorneyData>
                    {
                        new PartyAttorneyData { FirstName = "Leila", LastName = "Morgan", Address = "401 North Michigan Avenue, Chicago" },
                        new PartyAttorneyData { FirstName = "Victor", LastName = "Santos", Address = "28 South LaSalle Street, Chicago" },
                        new PartyAttorneyData { FirstName = "Hannah", LastName = "Price", Address = "612 West Randolph Street, Chicago" },
                        new PartyAttorneyData { FirstName = "Owen", LastName = "Baker", Address = "95 East Wacker Drive, Chicago" }
                    }},
                    new PartyData { FirstName = "David", LastName = "Lee", Address = "Seattle", PartyAttorneys = new List<PartyAttorneyData>
                    {
                        new PartyAttorneyData { FirstName = "Isabella", LastName = "Ward", Address = "600 University Street, Seattle" },
                        new PartyAttorneyData { FirstName = "Gabriel", LastName = "Cruz", Address = "1450 Fourth Avenue, Seattle" },
                        new PartyAttorneyData { FirstName = "Chloe", LastName = "Nguyen", Address = "901 Fifth Avenue, Seattle" },
                        new PartyAttorneyData { FirstName = "Mason", LastName = "Kelly", Address = "72 Pine Street, Seattle" }
                    }}
                },
                    CurrentUser = new CurrentUserData
                {
                    CurrentFirstName = "John",
                    CurrentLastName = "Doe",
                    CurrentEmail = "john.doe@example.com"
                }
            },
            new CaseData
            {
                CaseNumber = "2026-CV-001238",
                CaseCaption = "Martin v. Smith",
                Parties = new List<PartyData>
                {
                    new PartyData { FirstName = "Anna", LastName = "Martin", Address = "Denver", PartyAttorneys = new List<PartyAttorneyData>
                    {
                        new PartyAttorneyData { FirstName = "Liam", LastName = "Hughes", Address = "1700 Lincoln Street, Denver" },
                        new PartyAttorneyData { FirstName = "Zoe", LastName = "Campbell", Address = "455 Sherman Street, Denver" },
                        new PartyAttorneyData { FirstName = "Adrian", LastName = "Flores", Address = "88 South Broadway, Denver" },
                        new PartyAttorneyData { FirstName = "Nina", LastName = "Russell", Address = "230 East Colfax Avenue, Denver" }
                    }}
                },
                    CurrentUser = new CurrentUserData
                {
                    CurrentFirstName = "John",
                    CurrentLastName = "Doe",
                    CurrentEmail = "john.doe@example.com"
                },
                Dates = CreateDatesData()
            }
        };

        // CaseId is stable for the sample run: index + 1 style ids (101, 102, 103).
        private static int IdFor(CaseData c) => 100 + _cases.IndexOf(c) + 1;

        private static DatesData CreateDatesData()
        {
            var today = DateTime.Today;
            return new DatesData
            {
                Today = FormatDate(today),
                TodayCapitals = FormatDate(today).ToUpperInvariant(),
                Day5 = FormatDate(today.AddDays(5)),
                Day10 = FormatDate(today.AddDays(10)),
                Day15 = FormatDate(today.AddDays(15)),
                Day20 = FormatDate(today.AddDays(20)),
                Day30 = FormatDate(today.AddDays(30)),
                Day40 = FormatDate(today.AddDays(40)),
                Day45 = FormatDate(today.AddDays(45)),
                Day50 = FormatDate(today.AddDays(50)),
                Day60 = FormatDate(today.AddDays(60)),
                Day90 = FormatDate(today.AddDays(90)),
                Day180 = FormatDate(today.AddDays(180)),
                Day365 = FormatDate(today.AddDays(365))
            };
        }

        private static string FormatDate(DateTime date) => date.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);

        /// <summary>Search by keyword over case number and caption. Returns only matching summaries, never parties.</summary>
        public static List<CaseInfo> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _cases.Select(ToInfo).ToList();
            }

            return _cases
                .Where(c => (c.CaseNumber ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                         || (c.CaseCaption ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(ToInfo)
                .ToList();
        }

        /// <summary>Load one full case (with parties) by id. Called only for cases the user selected.</summary>
        public static CaseData GetCase(int caseId)
        {
            var c = _cases.FirstOrDefault(x => IdFor(x) == caseId);
            if (c == null) return null;
            return new CaseData
            {
                CaseId = caseId,
                CaseNumber = c.CaseNumber,
                CaseCaption = c.CaseCaption,
                CurrentUser = new CurrentUserData
                {
                    CurrentFirstName = c.CurrentUser.CurrentFirstName,
                    CurrentLastName = c.CurrentUser.CurrentLastName,
                    CurrentEmail = c.CurrentUser.CurrentEmail
                },
                Dates = new DatesData
                {
                    Today = c.Dates.Today,
                    TodayCapitals = c.Dates.TodayCapitals,
                    Day5 = c.Dates.Day5,
                    Day10 = c.Dates.Day10,
                    Day15 = c.Dates.Day15,
                    Day20 = c.Dates.Day20,
                    Day30 = c.Dates.Day30,
                    Day40 = c.Dates.Day40,
                    Day45 = c.Dates.Day45,
                    Day50 = c.Dates.Day50,
                    Day60 = c.Dates.Day60,
                    Day90 = c.Dates.Day90,
                    Day180 = c.Dates.Day180,
                    Day365 = c.Dates.Day365
                },
                Parties = c.Parties.Select(p => new PartyData
                {
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Address = p.Address,
                    PartyAttorneys = p.PartyAttorneys?.Select(a => new PartyAttorneyData
                    {
                        PartyAttorneyId = a.PartyAttorneyId,
                        FirstName = a.FirstName,
                        LastName = a.LastName,
                        Address = a.Address
                    }).ToList()
                }).ToList()
            };
        }

        private static CaseInfo ToInfo(CaseData c) => new CaseInfo
        {
            CaseId = IdFor(c),
            CaseNumber = c.CaseNumber,
            CaseCaption = c.CaseCaption
        };
    }
}
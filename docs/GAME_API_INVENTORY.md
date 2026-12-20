# Game API inventory

Names only, as the game's type list gives them. Grades as in the reconnaissance. "Found" means the name exists, not that its value was read.

## Access
| What | Name | Grade |
|---|---|---|
| Binding system | `SI.Bindable.BindingSubsystem`, `BindingUtils.Request` | Verified |
| Values | `SI.Core.TypedValue` | Verified |
| Start of the chain | `GameReference` > `GameCurrentManager` > `ManagedClubTeam` > `Club`, `Players` | Verified |
| Busy state | `ContinueManagerModule` `IsProcessing`, `IsLoading` | Verified |
| Page manager | `SI.Bindable.PanelManager.Open`, `GetAllOpenPanels` | `GetAllOpenPanels` Verified; `Open` ran without an error, result to be confirmed |
| A page's own values | `Panel.Key` with `Bindings.Get` | Verified |
| Giving a layout its values | `SI.Bindable.BindingRoot.Bind` | Verified with `PersonPicture` |
| Texts in FM's language | `SI.Translation.TranslationManager.Translate` | Experiment |
| Skins | `FM.Lattice.LatticeSubsystem`, `SkinCatalog`, `SkinManifest` | Found |
| Generated faces | `FM.UI.NewGenPortraitManager` | Found |

## Player (1,321 properties)
| Needed | Property | Grade |
|---|---|---|
| Name, age, number | `Name`, `Age`, `UniqueId` | Verified |
| Positions | `NaturalPositionShortString`, `BestPositionShortString` | Verified |
| Wage, value | `ContextContractWeeklyWage`, `TransferValueRange` | Verified |
| Shirt number | `SquadNumber` | Found |
| Preferred foot | `Footedness` | Found, meaning of the value not checked |
| Attributes | `AttributesTechnical`, `AttributesMental`, `AttributesPhysical`, `AttributesGoalkeeping`, `AttributesSetPieces` | Found |
| Comparison | `AttributesComparison…`, `ComparisonStatsByScope` | Found |
| Season | `AverageRating`, `Appearances`, `Goals`, `Assists`, `ExpectedGoals` | Found |
| Club appearances this season | `ClubAppearancesThisSeason` | Verified |
| Condition | `Condition`, `Sharpness`, `OverallInjuryRisk` | Found |
| Medical | `CurrentInjury`, `InjuriesHistory`, `InjuryRiskLevel` | Found |
| Morale | `Morale`, `MoraleString`, `Happiness…` | Found |
| Development | `AbilityProgressHistory` | Found |
| Career | `CareerStatsPerSeason`, `CareerMilestones`, `JobHistory` | Found |
| Ability | `CurrentAbilityStarRange`, `PotentialAbilityStarRange`, `BestRole` | Found |
| Contract | contract record, 130 properties | Found |

## Club (520) and team (484)
| Needed | Property | Grade |
|---|---|---|
| Name, reputation | `Name`, `Reputation` | Verified |
| Colours | `PrimaryColor`, `SecondaryColor`, `TitlebarBackgroundColour` | Verified |
| Budgets | `TransferBudget`, `RemainingWageBudget` | Verified |
| Wages | `CurrentWageSpending`, `CommittedWageSpending`, `WageBudget` | Found |
| Money | `OverallBalance`, `FinancialStatus`, `FinanceBalanceHistory` | Found |
| Sponsors | `SponsorshipsData`, `TotalSponsorshipIncomeThisSeason` | Found |
| Attendance | `AverageOrExpectedAttendance`, `HighestAttendance` | Found |
| Honours, history | `HistoryHonours`, `LeagueHistory`, `AllTime…Records` | Found |
| Facilities | `TrainingFacilityRating`, `YouthFacilityRating`, `CorporateFacilityRating` | Found |
| Board | `BoardMembers`, `BoardCulture`, `BoardRequests` | Found |
| League place, form | `LeaguePosition`, `RecentFormValues`, `RecentFormFixtures` | Found |
| Fixtures | `NextFixture`, `Next5Fixtures`, `FixtureList` | Found |
| Depth | `TeamSquadPositionDepth`, `SquadPositionDepthAndQualityOverview` | Found |
| Dynamics | `HierarchyTeamLeaders`, `HierarchyHighlyInfluential` | Found |

## Not found under an obvious name
Total squad value (only `FirstTeamAverageValue`), one "board confidence" figure, the stadium's name and capacity on the club itself. FM shows them somewhere, so they are **Unknown**, not missing. Debug properties are never used.

## Forbidden
Any `…EditSession` property, and anything whose name starts with `Debug` or `FinanceDebug`.

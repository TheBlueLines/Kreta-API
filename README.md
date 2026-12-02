# Kréta API

C# könyvtár a KRÉTA 2026-os rendszeréhez: IDP bejelentkezés (OAuth 2.0 Authorization Code + PKCE),
mobil API, DKT (jogosítvány), e-ügyintézés, IER és nyilvános intézménylista.

- Célkeretrendszer: **.NET 10** (`net10.0`)
- Verzió: **5.18.0** (a KRÉTA 2026-os Android kliensével szinkronban)
- Névtér: `TTMC.Kréta`
- API dokumentáció: <https://nzx.hu/kreta-api/>

## Telepítés

NuGet-csomag nem érhető el, a könyvtárat forrásból vagy a Releases oldalról lehet használni.

Release-ből: töltsd le a `Kreta.dll`-t (és ha kell, a `Kreta.pdb`-t) a
[Releases](https://github.com/TheBlueLines/Kreta-API/releases) oldalról, majd add hozzá referenciaként.

Forrásból:

```bash
git clone https://github.com/TheBlueLines/Kreta-API.git
cd Kreta-API
dotnet build -c Release
```

```xml
<ItemGroup>
  <ProjectReference Include="..\Kréta API\Kréta API.csproj" />
</ItemGroup>
```

## Bejelentkezés

A bejelentkezést az IDP végzi, a könyvtár a teljes folyamatot végigviszi: PKCE kód generálása,
az IDP bejelentkezési űrlapjának kitöltése (sütikkel), szükség esetén a kétfaktoros kód beküldése,
majd az engedélyezési kód becserélése tokenre. A végeredmény egy `Authentication` példány.

```csharp
using TTMC.Kréta;

IDP idp = new();
Authentication auth = idp.Login("farkas-support", "felhasznalonev", "jelszo");

string accessToken = auth.accessToken!;
```

Az első paraméter az iskola egyedi kódja (institute code), amit a bejelentkezési oldal kér.

### Kétfaktoros azonosítás

Ha a fiókon be van kapcsolva a kétfaktoros azonosítás, a hitelesítő alkalmazás által generált
hatjegyű kódot negyedik paraméterként kell átadni. Kód nélkül a hívás kivételt dob, mert az IDP
a kétfaktoros oldalra irányít.

```csharp
Authentication auth = idp.Login("farkas-support", "felhasznalonev", "jelszo", "123456");
```

### Token frissítése

A hozzáférési token `expiresIn` másodpercig (jellemzően 30 percig) érvényes. Utána a refresh
tokennel kérhető új. A szerver új refresh tokent ad, ezért mindig a frissített értéket tárold.

```csharp
Authentication refreshed = idp.RefreshToken("farkas-support", auth.refreshToken!);
auth = refreshed;
```

### Az `Authentication` mezői

| Mező | JSON név | Típus | Jelentés |
| --- | --- | --- | --- |
| `accessToken` | `access_token` | `string?` | a mobil/DKT/e-ügyintézés hívásokhoz |
| `refreshToken` | `refresh_token` | `string?` | új token kéréséhez (rotálódik) |
| `idToken` | `id_token` | `string?` | JWT, a felhasználó azonosító adataival |
| `expiresIn` | `expires_in` | `int` | a token élettartama másodpercben |
| `tokenType` | `token_type` | `string?` | jellemzően `Bearer` |

### Saját kliens és scope

Alapértelmezésben a 2026-os diákkliens (`kreta-ellenorzo-student-mobile-android`) és a hozzá
tartozó redirect URI, illetve a mobil API-khoz szükséges scope-ok vannak beállítva. Ezek a
konstruktorban felülírhatók:

```csharp
IDP idp = new(
    baseAddress: "https://idp.e-kreta.hu",
    clientId: IDP.MobileClientId,
    redirectUri: IDP.MobileRedirectUri,
    scope: "openid offline_access");
```

Elérhető konstansok: `IDP.StudentClientId`, `IDP.StudentRedirectUri`, `IDP.MobileClientId`,
`IDP.MobileRedirectUri`.

> Megjegyzés: a `kreta-ellenorzo-mobile-android` klienssel a bejelentkezés működik, de a
> token frissítése `invalid_request` hibát ad, ezért maradj a diákkliensnél.

### Hibák

A `Login` és a `RefreshToken` `Exception`-t dob, az üzenet az IDP-től származik (például
`A megadott felhasználónév/jelszó párral nem található felhasználó a rendszerben.`,
`Helytelen hitelesítő kód!`, `invalid_grant`).

```csharp
try
{
    Authentication auth = idp.Login("farkas-support", "felhasznalonev", "jelszo");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
```

## Mobil API

A tanulói adatokhoz, órarendhez, jegyekhez és a többi mobil végponthoz. A konstruktor második
paramétere a bejelentkezésből kapott hozzáférési token.

```csharp
MobileApi mobileApi = new("farkas-support", auth.accessToken!);
```

### Tanuló adatai

```csharp
Student student = mobileApi.GetStudent();
StudentExtraData extra = mobileApi.GetStudentExtraData();
Guardian4T guardian = mobileApi.GetGuardian4T();
```

### Órarend

```csharp
List<TimeTableWeek> weeks = mobileApi.GetTimeTableWeeks(DateTime.Today, DateTime.Today.AddDays(7));
List<Lesson> lessons = mobileApi.GetLessons(DateTime.Today.AddDays(-7), DateTime.Today);
Lesson lesson = mobileApi.GetLesson("oraUid");
```

A `GetTimeTableWeeks` két dátumot vár (nincs alapértelmezés), a `GetLessons` és a többi listás
lekérdezés opcionális `fromDate`/`toDate` paraméterrel szűkíthető.

### Jegyek és átlagok

```csharp
List<Evaluation> evaluations = mobileApi.GetEvaluations(DateTime.Today.AddMonths(-1), DateTime.Today);
List<SubjectAverage> subjectAverages = mobileApi.GetSubjectAverage("tantargyUid");
List<ClassAverage> classAverages = mobileApi.GetClassAverage("feladatUid");
```

### Házi feladatok és mérések

```csharp
List<Homework> homeworks = mobileApi.GetHomeworks();
Homework homework = mobileApi.GetHomework("haziFeladatId");
List<AnnouncedTest> announcedTests = mobileApi.GetAnnouncedTests();
```

### Hiányzások, feljegyzések, faliújság

```csharp
List<Omission> omissions = mobileApi.GetOmissions();
List<Note> notes = mobileApi.GetNotes();
List<NoticeBoardItem> noticeBoardItems = mobileApi.GetNoticeBoardItems();
```

### További lekérdezések

| Metódus | Visszatérés |
| --- | --- |
| `GetClassMaster(string? uids = null)` | `List<ClassMaster>` |
| `GetConsultingHours(DateTime? fromDate = null, DateTime? toDate = null)` | `List<ConsultingHourList>` |
| `GetConsultingHour(string uid)` | `ConsultingHour` |
| `GetGroups()` | `List<Group>` |
| `GetLEPEvents()` | `List<LepEvent>` |
| `GetNepEvents()` | `List<NepEvent>` |
| `GetQuestionnaires()` | `Questionnaires` |
| `GetSchoolYearCalendar()` | `SchoolYearCalendarEntry` |
| `GetStudyKit()` | `StudyKit` |
| `GetDigitalCertifications()` | `List<DigitalCertification>` |
| `getTeszekRegistration()` | `TeszekRegistration` |
| `GetDeviceGivenState()` | `bool` |
| `GetRegistrationEnabled()` | `bool` |
| `GetRegistrationState()` | `HttpContent` |

### Írási műveletek

```csharp
mobileApi.postContact("pelda@example.com", "+36301234567");
mobileApi.postBankAccountNumber(bankAccountNumber);
mobileApi.deleteBankAccountNumber();
mobileApi.updateGuardian4T(guardian4TPost);
mobileApi.postQuestionnaire(questionnairePost);
mobileApi.postReservation("foglalasUid");
mobileApi.postEmailVerification();
mobileApi.postAppUsage();
```

## DKT API (jogosítvány és órai feladatok)

A DKT az iskola saját hosztján fut, ezért itt is az intézménykód az első paraméter.

```csharp
DktApi dktApi = new("farkas-support", auth.accessToken!);

bool hasAccess = dktApi.getStudentHasAccessToDriversLicenseCourse();
bool active = dktApi.isDriversLicenseActiveForStudent();
DriversLicenseRegistrationStatus? status = dktApi.getDriversLicenseRegistrationStatus();

Classwork? classwork = dktApi.getClasswork("oraiFeladatId");
SubmittedHomework? submitted = dktApi.getSubmittedHomework("haziFeladatId");
```

Beadás és feltöltés: `saveHomeworkSolution`, `saveSolutionAttachment`, `saveHomeworkAttachment`,
`submitHomeworkSolution`, `submitClassworkSolution`, `putSaveSolution`, valamint a letöltő
metódusok (`getClassworkAttachments`, `getHomeworkSolutionAttachments`, `getSolutionAttachments`,
`getClassworkAttachmentUrl`, `getHomeworkSolutionAttachmentUrl`, `getClassworkSolutionAttachmentUrl`).

## e-Ügyintézés

```csharp
EAdminApi eAdminApi = new(auth.accessToken!);

List<MailboxItem> messages = eAdminApi.getMessages();
MailboxItem message = eAdminApi.getMessage(12345);
List<Case> cases = eAdminApi.getCases();
```

További lehetőségek: `createAttachment(Stream, string)`, `downloadAttachment(string url)`,
`deleteMessagePermanently(bool isKuka, params long[] azonositok)`, `createRectification`,
`createTmgiCase`, `getAddressableClasses`, `getClassMasters`, `getDirectors`, `getAdministrators`,
`getCurrentInstitutionDetails`, `getChildData`, `getMessageLimitations`.

## IER

```csharp
IerApi ierApi = new(auth.accessToken!);
bool enabled = ierApi.getIerEnabled();
```

## Globális API (intézménylista)

Bejelentkezés nélkül hívható, az összes KRÉTA-intézmény kódját és nevét adja vissza; hasznos a
felhasználó által megadott intézménykód ellenőrzéséhez.

```csharp
GlobalApi globalApi = new();
List<Institute> institutes = globalApi.GetInstitutes();
```

## Hibakezelés

A szerver hibaüzeneteit a hívások `Exception` formájában dobják, az üzenet a KRÉTA válaszából
származik. A mobil API hibaalakja a `MobileException` (`ExceptionId`, `ExceptionType`, `Message`,
`ErrorList`), így a hiba típusa és a mezőnkénti üzenetek is elérhetők.

```csharp
try
{
    List<Homework> homeworks = mobileApi.GetHomeworks();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
```

Gyakori válasz: `{"ExceptionType":"IntezmenyMarTanevetValtott", "Message":"..."}` – ilyenkor a
tanévváltás miatt az előző tanév adatai nem kérhetők le.

## Tesztkörnyezet, testreszabás

Minden API-osztály fogad `baseAddress` paramétert, így teszt- vagy másik környezet ellen is
futtatható:

```csharp
MobileApi mobileApi = new(
    instituteCode: "farkas-support",
    accessToken: auth.accessToken!,
    apiKey: "21ff6c25-d1da-4a68-a811-c881a6057463",
    baseAddress: "https://{instituteCode}.e-kreta.hu");
```

A `MobileApi` a `{instituteCode}` helyőrzőt az intézménykódra cseréli.

## Verziók

A kiadásokat és a változáslistát a [Releases](https://github.com/TheBlueLines/Kreta-API/releases)
oldalon találod. A legutóbbi verzió a KRÉTA 2026-os Android kliensének (5.18.0) végpontjait követi;
a törő változások (például a `DktApi` intézménykódos konstruktora) a kiadások leírásában szerepelnek.

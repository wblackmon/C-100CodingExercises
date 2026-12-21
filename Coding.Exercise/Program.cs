using Coding.Exercise.Utilities;
using Coding.Exercise;
using EnumerablePrinter.Extensions;

Console.WriteLine("Hello, CSharp Coders!");

var players = new Dictionary<string, int>
{
    { "Anna", 45 },
    { "Ben", 80 },
    { "Uki", 70 },
    { "Cara", 100 }, //cheating score - we should stop right there
    { "Derek", 90 },
    { "Ella", 70 }
};

var qualifiedPlayers = Exercise.GetQualifiedPlayers(players);
qualifiedPlayers.Print();

var qulifiedPlayersLinq = Exercise.GetQualifiedPlayersLinq(players);
qulifiedPlayersLinq.Print();

// Benchmark
MethodBenchmark.Run(
    "foreach",
    () => Exercise.GetQualifiedPlayers(players));

MethodBenchmark.Run(
    "LINQ",
    () => Exercise.GetQualifiedPlayersLinq(players));

var breaks = new List<(DateTime, DateTime)>
{
    (new DateTime(2023, 4, 1, 9, 0, 0), new DateTime(2023, 4, 1, 9, 15, 0)),
    (new DateTime(2023, 4, 1, 12, 30, 0), new DateTime(2023, 4, 1, 13, 0, 0)),
    (new DateTime(2023, 4, 1, 15, 45, 0), new DateTime(2023, 4, 1, 16, 0, 0))
};

var breakTime = Exercise.CalculateTotalBreakTime(breaks);
breakTime.Print();

var breakTimeLINQ = Exercise.CalculateTotalBreakTimeLINQ(breaks);
breakTimeLINQ.Print();

// Benchmark
MethodBenchmark.Run(
    "foreach",
    () => Exercise.CalculateTotalBreakTime(breaks));

MethodBenchmark.Run(
    "LINQ",
    () => Exercise.CalculateTotalBreakTimeLINQ(breaks));

var player = new Player
{
    Statistics = new Statistics { HighestScore = null }
};

Exercise.UpdateHighestScore(player, 100);
// player.Statistics.HighestScore is now 100

Exercise.UpdateHighestScore(player, 90);
// score is lower than current — no change

Exercise.UpdateHighestScore(player, 150);
// score is higher — should update
// player.Statistics.HighestScore is now 150

var result = Exercise.CalculateShippingCost(30, false); // => 10
result.Print();

result = Exercise.CalculateShippingCost(30, true);  // => 5
result.Print();

result = Exercise.CalculateShippingCost(60, false); // => 5
result.Print();

result = Exercise.CalculateShippingCost(60, true);  // => 0
result.Print();

bool boolResult = Exercise.TryExtractDateComponents(
    dateInput: "2024-12-15",
    year: out var y,
    month: out var m,
    day: out var d
);
y.Print();
m.Print();
d.Print();
// result == true, y == 2024, m == 12, d == 15

boolResult = Exercise.TryExtractDateComponents(
    dateInput: "not-a-date",
    year: out y,
    month: out m,
    day: out d
);
y.Print();
m.Print();
d.Print();
// result == false, y/m/d == 0

string[] inputs = { "radar", "hello", "racecar", "madam", };

foreach (string str in inputs)
{
    bool isPalindrome = Exercise.IsPalindrome(str);
    string printPalindrome = PalindromeResult(isPalindrome, str);
    printPalindrome.Print();
}
// Benchmark
MethodBenchmark.Run(
    "while",
    () => Exercise.IsPalindrome(inputs[0]));

MethodBenchmark.Run(
    "LINQ",
    () => Exercise.IsPalindromeLINQ(inputs[0]));

// => false (space)

string PalindromeResult(bool isPalindrome, string input)
{
    return $"{input}: {isPalindrome}";
}

var schedule = new WeekSchedule();
schedule[DayOfWeek.Monday] = "Gym";
schedule.Schedule.Print();
schedule["Friday"] = "Dinner with friends";
schedule.Schedule.Print();

var mondayNote = schedule["monday"];   // => "Gym" (case-insensitive)
mondayNote.Print();
var fridayNote = schedule[DayOfWeek.Friday]; // => "Dinner with friends"
fridayNote.Print();
var tuesdayNote = schedule["Tuesday"]; // => null
tuesdayNote.Print();

schedule.Schedule.Print();

// schedule["Funday"]; // => throws ArgumentException

var rangeResult = Exercise.SumInRange(start: 1, end: 4, 10, 20, 30, 40, 50);
// => 90 (20 + 30 + 40)
rangeResult.Print();
rangeResult = Exercise.SumInRangeSlice(start: 1, end: 4, 10, 20, 30, 40, 50);
rangeResult.Print();
rangeResult = Exercise.SumInRangeLINQ(start: 1, end: 4, 10, 20, 30, 40, 50);
rangeResult.Print();

rangeResult = Exercise.SumInRange(start: 4, end: 2, 10, 20, 30, 40, 50);
// => 0 (start >= end, so return 0)
rangeResult.Print();

rangeResult = Exercise.SumInRange(start: -2, end: 2, 5, 10, 15);
// => 15 (5 + 10)
rangeResult.Print();

var objectList = new List<object> { 42, "hello", 99, new DateTime(2020, 1, 1), "world" };

var separateResult = Exercise.SeparateObjects(objectList);
separateResult.Print();

MethodBenchmark.Run(
    "foreach",
    () => Exercise.SeparateObjects(objectList));

MethodBenchmark.Run(
    "LINQ",
    () => Exercise.SeparateObjectsLINQ(objectList));
// separateResult.ints = [42, 99]
// separateResult.strings = ["hello", "world"]
// separateResult.unknownCount = 1

var structSumList = new List<int> { 100, 200, 300 };
var strictSumResult = Exercise.StrictSum(structSumList);
// => 600
strictSumResult.Print();

MethodBenchmark.Run(
    "foreach",
    () => Exercise.StrictSum(structSumList));

MethodBenchmark.Run(
    "LINQ",
    () => Exercise.StrictSumLINQ(structSumList));

var strictSumOverflow = new List<int> { int.MaxValue, 1 };
// This call would throw an OverflowException:
Exercise.StrictSum(strictSumOverflow);

var safeSumInput = new List<int>
{
    1_000_000_000,
    1_000_000_000,
    1_000_000_000
};

var longResult = Exercise.SafeSum(safeSumInput);
longResult.Print();

MethodBenchmark.Run(
    "foreach",
    () => Exercise.SafeSum(safeSumInput));

MethodBenchmark.Run(
    "LINQ",
    () => Exercise.SafeSumLINQ(safeSumInput));

var basicFormatter = new TextFormatter();
var shoutFormatter = new ShoutFormatter();
var whisperFormatter = new WhisperFormatter();

var basicResult = basicFormatter.Format("  hello world  ");
basicResult.Print();
// => "Message: hello world"  
var shoutResult = shoutFormatter.Format("  coding is fun  ");
shoutResult.Print();
// => "SHOUT: CODING IS FUN!!!"  
var whisperResult = whisperFormatter.Format("  Secret  ");
whisperResult.Print();
// => "whisper: (secret)"  

var readUntilEndMarkerResult = Exercise.ReadUntilEndMarker("hello_world_END_extra");
readUntilEndMarkerResult.Print();
// => "hello_world"

readUntilEndMarkerResult = Exercise.ReadUntilEndMarker("no_marker_here");
readUntilEndMarkerResult.Print();
// => "no_marker_here"

readUntilEndMarkerResult = Exercise.ReadUntilEndMarker("start_END_middle_END_end");
readUntilEndMarkerResult.Print();
// => "start"

var dayOfWeekResult1 = DayOfWeek.Friday.IsWeekend();    // => false
dayOfWeekResult1.Print();
dayOfWeekResult1 = DayOfWeek.Sunday.IsWeekend();    // => true
dayOfWeekResult1.Print();

var countHalvingsResult = Exercise.CountHalvings(8);      // => 4 (8 → 4 → 2 → 1 → 0.5)
countHalvingsResult.Print();
countHalvingsResult = Exercise.CountHalvings(0.75);   // => 1 (0.75 → 0.375)
countHalvingsResult.Print();
countHalvingsResult = Exercise.CountHalvings(-5);   // => ArgumentException
countHalvingsResult.Print();

var notifications = new List<INotification>
{
    new EmailNotification(),
    new SmsNotification()
};

Exercise.SendToAll(notifications, "user@example.com", "Hello!");
// Output:  
// [Email] To: user@example.com — Message: Hello!  
// [SMS] To: user@example.com — Message: Hello!  

var generator = new DiscountCodeGenerator(new RandomWrapper());
int[] values = [0, 25, 26, 35];
foreach (var item in values)
{
    string randomCode = generator.GenerateDiscountCode(item);
    randomCode.Print();
}
string code = generator.GenerateDiscountCode(6);
code.Print();
// Possible output: "K9P2MX" or "X7J4QH" (varies due to randomness)
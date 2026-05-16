// int x = 0;
// while (x < 10)
// {
//   WriteLine(x);
//   x++;
// }

int MAX_RETRIES = 3;

string? actualPassword = "Pa$$w0rd";
string? password;
int retry = 0;

do
{
  Write("Enter your password: ");
  password = ReadLine();
  retry++;
}
while (password != actualPassword && retry < MAX_RETRIES);

if (retry >= MAX_RETRIES)
{
  WriteLine("Failed");
  return;
}

WriteLine("Correct!");
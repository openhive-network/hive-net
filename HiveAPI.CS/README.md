# Hive.NET

Microsoft C#.NET classes to interact with the Hive blockchain.

### Option 1 - Using Microsoft Visual Studio VB.NET classes

Create a VB.NET project and add following files:
  
```
Cbase58.cs
CHiveAPI.cs
CHived.cs
CHiveWallet.cs
COperations.cs
CSerializer.cs
```

Add the provided `Newtonsoft.Json.dll` and `Cryptography.ECDSA.dll` to you project dependencies

### Option 2 Using Microsoft Visual Studio VB.NET project

Create a new VB.NET solution and add the existing `HiveAPI.CS.csproj` project


That's it ! You're now ready to interact with any Hive node, either local or remote 

## Remark

The **CHived** class exposes the hived API to retrieve blockchain information and broadcast transactions

The **CHiveWallet** class exposes the cli_wallet API to interact with cli_wallet

## IMPORTANT NOTE

    THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
    THE SOFTWARE.

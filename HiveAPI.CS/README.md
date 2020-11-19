# Hive.NET

Microsoft C#.NET classes to interact with the Hive blockchain.

###Using Microsoft Visual Studio VB.NET classes
Create a VB.NET project and add following files:
```
CHiveAPI.cs
CHived.cs
CHiveWallet.cs
```

If you don't have Json.NET from Newtonsoft installed, simply add the provided Newtonsoft.Json.dll to you project references

That's it ! You're now ready to interact with any Hive node, either local or remote 

## Remark
The **CHived** class exposes hived API to retrieve blockchain information

The **CHiveWallet** class exposes cli_wallet API to interact with cli_wallet

## IMPORTANT NOTE

    THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
    THE SOFTWARE.

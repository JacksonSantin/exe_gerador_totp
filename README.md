# TOTP Authenticator

Aplicativo de desktop para Windows que gera códigos TOTP de duas etapas (2FA),
igual ao Google Authenticator / Authy. Escrito em **C# (.NET 8 / WinForms)**.

O `.exe` é **autocontido**: roda em qualquer Windows 64-bit **sem precisar instalar
o .NET** nem nenhuma outra dependência. Você nunca precisa instalar nada de
desenvolvimento na sua máquina — o **GitHub Actions** compila tudo para você.

## O que você recebe ao publicar no GitHub

A cada push, o GitHub Actions gera dois arquivos para download:

- **`TotpAuthenticator-portable.exe`** — versão portátil. Baixou, clicou, abriu. Não instala nada.
- **`TotpAuthenticator-Setup.exe`** — instalador. Cria atalhos e registra o programa em
  *Configurações → Aplicativos*, permitindo **instalar e desinstalar livremente**
  (inclusive sem ser administrador, instalando só para o seu usuário).

## Passo a passo

### 1. Subir o projeto no GitHub
1. Crie um repositório novo (ex.: `totp-authenticator`).
2. Suba **todo o conteúdo desta pasta** (incluindo `.github/`, `src/` e `installer/`).
   Pelo site dá para arrastar os arquivos, ou via git:
   ```bash
   git init
   git add .
   git commit -m "TOTP Authenticator"
   git branch -M main
   git remote add origin https://github.com/SEU_USUARIO/totp-authenticator.git
   git push -u origin main
   ```

### 2. Deixar o GitHub gerar o .exe
- Assim que o push terminar, vá na aba **Actions** do repositório. O job `build` roda sozinho.
- Quando ficar verde, abra a execução e baixe o artefato **`TotpAuthenticator`** (um `.zip`
  com os dois `.exe`).
- *(opcional)* Se você precisar do botão de Actions, ele já está habilitado por padrão.

### 3. (Opcional) Gerar uma Release com download direto
Crie uma tag começando com `v` para publicar uma Release com os arquivos anexados:
```bash
git tag v1.0.0
git push origin v1.0.0
```
Os `.exe` aparecem em **Releases**, com link de download direto (sem precisar descompactar artefato).

### 4. Rodar / instalar no Windows
- **Portátil:** dê dois cliques em `TotpAuthenticator-portable.exe`.
- **Instalado:** rode `TotpAuthenticator-Setup.exe` e siga o assistente.
  Para desinstalar: *Configurações → Aplicativos → TOTP Authenticator → Desinstalar*.

> Por ser um app sem assinatura digital paga, o Windows SmartScreen pode mostrar um aviso
> na primeira execução. Clique em **Mais informações → Executar assim mesmo**.

## Como usar o aplicativo
1. Clique em **+ Adicionar**.
2. Cole um **URI `otpauth://`** (o conteúdo do QR code de 2FA) **ou** digite o **secret em Base32**
   e, se quiser, o emissor/conta.
3. Os códigos aparecem em cartões e se renovam a cada 30 segundos (ou conforme o período da chave).
4. Clique em **Copiar** (ou dê dois cliques no código) para copiar para a área de transferência.

## Onde ficam os dados
As contas são salvas em `%APPDATA%\TotpAuthenticator\accounts.dat`, **criptografadas com o
DPAPI do Windows** atrelado ao seu usuário. Outro usuário ou outra máquina não conseguem ler
os secrets. Como é uma cópia local, faça seu próprio backup das chaves originais.

## Estrutura do projeto
```
.
├── .github/workflows/build.yml   # compila o exe + instalador no GitHub Actions
├── installer/setup.iss           # script do instalador (Inno Setup)
├── src/                          # código-fonte C#
│   ├── TotpAuthenticator.csproj
│   ├── Program.cs
│   ├── Totp.cs                   # algoritmo TOTP (RFC 6238)
│   ├── Base32.cs                 # decodificação Base32 (RFC 4648)
│   ├── OtpAuthUri.cs             # parse de otpauth://
│   ├── Account.cs / AccountStore.cs
│   ├── AccountRow.cs             # cartão de uma conta
│   ├── MainForm.cs / AddAccountForm.cs
├── .gitignore
└── README.md
```

## (Opcional) Compilar localmente
Só se você tiver o SDK do .NET 8 instalado — **não é necessário**, mas funciona:
```bash
dotnet publish src/TotpAuthenticator.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```
O executável fica em `publish/TotpAuthenticator.exe`.

## Aviso
Use por sua conta e risco. Guarde sempre os códigos/QR de recuperação originais dos seus serviços.

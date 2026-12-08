# MCP kullanım örnekleri

## Inspector ile bağlantı

Uygulamayı `dotnet run --launch-profile http` ile başlatın. Üye hesabınızla `/api/auth/token` üzerinden `accessToken` alın.

Inspector için Node.js sürümü kullanılan Inspector paketinin engine koşulunu karşılamalıdır. Inspector 2.19.0 için Node.js 24.22.1 kullanılabilir.

```sh
npx --yes @modelcontextprotocol/inspector@2.19.0 --web
```

Inspector arayüzünde Streamable HTTP sunucusu ekleyin, adresi `http://localhost:5080/mcp` olarak girin. Custom Headers bölümüne `Authorization` adıyla `Bearer <accessToken>` değerini ekleyin. Inspector'ın kendi arayüz erişim token'ı ile kliniğin bearer token'ı farklıdır. Bağlandıktan sonra araç listesini açın.

Alternatif olarak aşağıdaki yapılandırmayı depo dışında bir JSON dosyasına kaydedip `npx --yes @modelcontextprotocol/inspector@2.19.0 --web --config /dosyanin/yolu/inspector.json` komutunu kullanabilirsiniz. `<TOKEN>` yerine kendi erişim token'ınızı yazın ve bu dosyayı Git'e eklemeyin.

```json
{
  "mcpServers": {
    "Klinik": {
      "type": "http",
      "url": "http://localhost:5080/mcp",
      "headers": { "Authorization": "Bearer <TOKEN>" }
    }
  }
}
```

17 Aralık 2026 tarihinde Inspector 2.19.0 ile bağlantı kuruldu, üç araç listelendi ve `asi_takvimi` çağrısı başarılı tamamlandı. İsteğe bağlı `hayvanId` alanı için gösterilen şema taşınabilirliği uyarısı çağrıyı engellemedi.

![MCP Inspector araç listesi ve aşı takvimi çağrısı](screenshots/mcp-inspector.jpg)

## Araç çağrıları

Aşağıdaki örnekler çalışan sunucudan alınan JSON-RPC yanıtlarıdır. HTTP isteğinde `Content-Type: application/json`, `Accept: application/json, text/event-stream`, `Authorization: Bearer <TOKEN>` ve `MCP-Protocol-Version: 2025-06-18` başlıkları kullanıldı. Streamable HTTP yanıtı SSE ise JSON gövdesi `data:` satırındadır.

### İsim belirsizliği

İstek:

```json
{
  "jsonrpc": "2.0",
  "id": 81,
  "method": "tools/call",
  "params": {
    "name": "asi_takvimi",
    "arguments": {
      "hayvanAdi": "Pamuk"
    }
  }
}
```

Yanıt:

```json
{
  "result": {
    "content": [
      {
        "type": "text",
        "text": "{\"message\":\"Ayn\\u0131 isimde birden fazla hayvan var. hayvanId ile tekrar \\u00E7a\\u011F\\u0131r\\u0131n.\",\"pets\":[{\"hayvanId\":1,\"name\":\"Pamuk\",\"species\":\"Kedi\",\"birthDate\":\"2024-01-15\"},{\"hayvanId\":2,\"name\":\"Pamuk\",\"species\":\"K\\u00F6pek\",\"birthDate\":\"2023-06-20\"}]}"
      }
    ]
  },
  "id": 81,
  "jsonrpc": "2.0"
}
```

### Hayvan seçerek aşı sorgulama

İstek:

```json
{
  "jsonrpc": "2.0",
  "id": 82,
  "method": "tools/call",
  "params": {
    "name": "asi_takvimi",
    "arguments": {
      "hayvanAdi": "Pamuk",
      "hayvanId": 1
    }
  }
}
```

Yanıt:

```json
{
  "result": {
    "content": [
      {
        "type": "text",
        "text": "{\"petId\":1,\"petName\":\"Pamuk\",\"history\":[],\"upcoming\":[],\"overdue\":[]}"
      }
    ]
  },
  "id": 82,
  "jsonrpc": "2.0"
}
```

### Gerçek randevu oluşturma

İstek:

```json
{
  "jsonrpc": "2.0",
  "id": 84,
  "method": "tools/call",
  "params": {
    "name": "randevu_olustur",
    "arguments": {
      "hayvanId": 1,
      "hizmetId": 1,
      "veterinerId": 1,
      "tarihSaat": "2026-12-18T11:30"
    }
  }
}
```

Yanıt:

```json
{
  "result": {
    "content": [
      {
        "type": "text",
        "text": "{\"id\":4,\"petId\":1,\"petName\":\"Pamuk\",\"veterinarianId\":1,\"veterinarianName\":\"Deniz Y\\u0131lmaz\",\"serviceName\":\"Genel Muayene\",\"startTime\":\"2026-12-18T11:30:00\",\"durationMinutes\":30,\"price\":500,\"status\":\"Pending\",\"examinationNote\":\"\"}"
      }
    ]
  },
  "id": 84,
  "jsonrpc": "2.0"
}
```

### Çakışan randevu

İstek:

```json
{
  "jsonrpc": "2.0",
  "id": 85,
  "method": "tools/call",
  "params": {
    "name": "randevu_olustur",
    "arguments": {
      "hayvanId": 1,
      "hizmetId": 1,
      "veterinerId": 1,
      "tarihSaat": "2026-12-18T11:30"
    }
  }
}
```

Yanıt:

```json
{
  "result": {
    "content": [
      {
        "type": "text",
        "text": "Bu saatte başka bir randevu var."
      }
    ],
    "isError": true
  },
  "id": 85,
  "jsonrpc": "2.0"
}
```

Aşı sorgusu örneği, örnek aşı kaydı eklenmeden önce alınmıştır. Boş `history`, `upcoming` ve `overdue` listeleri bu nedenle beklenen sonuçtur.

Uygun saat aracı için aynı endpoint'e şu parametrelerle `tools/call` gönderilir:

```json
{"jsonrpc":"2.0","id":20,"method":"tools/call","params":{"name":"uygun_saatler","arguments":{"hizmetId":1,"tarih":"2026-12-18"}}}
```

Tarih geçmişte kaldıysa gelecekteki bir gün seçin. Yanıttaki veteriner, başlangıç, süre ve ücret değerleriyle randevu oluşturulabilir. Kayıt anında uygunluk yeniden kontrol edilir.

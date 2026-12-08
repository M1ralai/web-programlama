# REST API istek ve yanıt örnekleri

Aşağıdaki yanıtlar 17 Aralık 2026 tarihindeki yerel çalıştırmadan alınmıştır. Kayıt numaraları ve örnek kullanıcılar bu veritabanına aittir. Yeni kurulumda kendi ID'lerinizi ve gelecekteki bir tarihi kullanın. Token yerine `<TOKEN>` gösterilir.

## Randevu oluşturma

```http
POST /api/appointments
Authorization: Bearer <TOKEN>
Content-Type: application/json

{"petId":1,"serviceId":1,"veterinarianId":1,"startTime":"2026-12-18T10:00:00"}
```

`201 Created`:

```json
{
  "id": 1,
  "petId": 1,
  "petName": "Pamuk",
  "veterinarianId": 1,
  "veterinarianName": "Deniz Yılmaz",
  "serviceName": "Genel Muayene",
  "startTime": "2026-12-18T10:00:00",
  "durationMinutes": 30,
  "price": 500,
  "status": "Pending",
  "examinationNote": ""
}
```

Aynı istek ikinci kez gönderildiğinde `409 Conflict`:

```json
{
  "error": "Bu saatte başka bir randevu var."
}
```

## Aşı takvimi

```http
GET /api/pets/1/vaccinations
Authorization: Bearer <TOKEN>
```

`200 OK`:

```json
{
  "petId": 1,
  "petName": "Pamuk",
  "history": [
    {
      "id": 1,
      "vaccineName": "Kuduz",
      "vaccinationDate": "2026-12-17",
      "nextDoseDate": "2027-12-17"
    }
  ],
  "upcoming": [
    {
      "id": 1,
      "vaccineName": "Kuduz",
      "vaccinationDate": "2026-12-17",
      "nextDoseDate": "2027-12-17"
    }
  ],
  "overdue": []
}
```

## Hizmet raporu

```http
GET /api/reports/services
Authorization: Bearer <ADMIN_TOKEN>
```

`200 OK` (muayene tamamlandıktan sonra):

```json
[
  {
    "serviceId": 2,
    "serviceName": "Aşı Uygulaması",
    "appointmentCount": 0,
    "completedCount": 0,
    "revenue": 0
  },
  {
    "serviceId": 1,
    "serviceName": "Genel Muayene",
    "appointmentCount": 5,
    "completedCount": 1,
    "revenue": 500
  }
]
```

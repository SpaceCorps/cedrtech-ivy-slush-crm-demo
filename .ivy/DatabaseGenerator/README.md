# Test21

## Run

```bash

dotnet run -- --data-provider Sqlite --connection-string "Data Source=C:\git\test\test21\db.sqlite" --seed-database --yes-to-all

```

## Schema

```dbml

Table customer {
  id int [pk, increment]
  name varchar [not null]
  email varchar [not null, unique]
  phone varchar
  address text
  created_at timestamp [not null]
  updated_at timestamp [not null]
}

Table agent {
  id int [pk, increment]
  first_name varchar [not null]
  last_name varchar [not null]
  email varchar [not null, unique]
  phone varchar
  created_at timestamp [not null]
  updated_at timestamp [not null]
}

Table deal_status {
  id int [pk, increment]
  name varchar [not null, unique]
  created_at timestamp [not null]
  updated_at timestamp [not null]
}

Table activity_type {
  id int [pk, increment]
  name varchar [not null, unique]
  created_at timestamp [not null]
  updated_at timestamp [not null]
}

Table communication_source {
  id int [pk, increment]
  name varchar [not null, unique]
  created_at timestamp [not null]
  updated_at timestamp [not null]
}

Table deal {
  id int [pk, increment]
  customer_id int [not null]
  agent_id int
  deal_status_id int [not null]
  title varchar [not null]
  amount decimal(12,2)
  close_date date
  created_at timestamp [not null]
  updated_at timestamp [not null]
}

Table activity {
  id int [pk, increment]
  deal_id int [not null]
  agent_id int [not null]
  activity_type_id int [not null]
  communication_source_id int [not null]
  notes text
  activity_date datetime [not null]
  created_at timestamp [not null]
  updated_at timestamp [not null]
}

Ref: deal.customer_id > customer.id
Ref: deal.agent_id > agent.id
Ref: deal.deal_status_id > deal_status.id
Ref: activity.deal_id > deal.id
Ref: activity.agent_id > agent.id
Ref: activity.activity_type_id > activity_type.id
Ref: activity.communication_source_id > communication_source.id

```

## Prompt

```
A database for a customer relationship management tool.
Entities: customers, deals, deal statuses, activities, activity types and agents and communication sources
```
